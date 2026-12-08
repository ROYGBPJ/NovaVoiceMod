using NAudio.Wave;

namespace NovaVoice.Audio;

/// <summary>
/// First-stage microphone monitor. Uses Windows MME devices through NAudio.
/// This is not a virtual microphone and does not yet apply voice effects.
/// </summary>
public sealed class AudioEngine : IDisposable
{
    private WaveInEvent? _capture;
    private WaveOutEvent? _playback;
    private BufferedWaveProvider? _buffer;
    private bool _disposed;

    public float InputGain { get; set; } = 1f;
    public bool IsRunning => _capture is not null && _playback is not null;

    public static IReadOnlyList<AudioDevice> GetInputDevices()
    {
        var devices = new List<AudioDevice>();
        for (var i = 0; i < WaveIn.DeviceCount; i++)
            devices.Add(new AudioDevice(i, WaveIn.GetCapabilities(i).ProductName));
        return devices;
    }

    public static IReadOnlyList<AudioDevice> GetOutputDevices()
    {
        var devices = new List<AudioDevice>();
        for (var i = 0; i < WaveOut.DeviceCount; i++)
            devices.Add(new AudioDevice(i, WaveOut.GetCapabilities(i).ProductName));
        return devices;
    }

    public void Start(int inputDeviceNumber, int outputDeviceNumber)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        Stop();

        if (inputDeviceNumber < 0 || inputDeviceNumber >= WaveIn.DeviceCount)
            throw new ArgumentOutOfRangeException(nameof(inputDeviceNumber), "Select an available microphone.");
        if (outputDeviceNumber < 0 || outputDeviceNumber >= WaveOut.DeviceCount)
            throw new ArgumentOutOfRangeException(nameof(outputDeviceNumber), "Select an available speaker or headset.");

        var format = new WaveFormat(44100, 16, 1);
        var buffer = new BufferedWaveProvider(format)
        {
            BufferDuration = TimeSpan.FromSeconds(2),
            DiscardOnBufferOverflow = true,
            ReadFully = true
        };

        var playback = new WaveOutEvent
        {
            DeviceNumber = outputDeviceNumber,
            DesiredLatency = 80,
            NumberOfBuffers = 3
        };
        var capture = new WaveInEvent
        {
            DeviceNumber = inputDeviceNumber,
            WaveFormat = format,
            BufferMilliseconds = 20,
            NumberOfBuffers = 3
        };

        capture.DataAvailable += (_, e) =>
        {
            try
            {
                PcmGain.Apply(e.Buffer.AsSpan(0, e.BytesRecorded), Math.Clamp(InputGain, 0f, 4f));
                buffer.AddSamples(e.Buffer, 0, e.BytesRecorded);
            }
            catch
            {
                // Never allow a processing exception to escape an audio callback.
            }
        };

        try
        {
            playback.Init(buffer);
            playback.Play();
            capture.StartRecording();
            _buffer = buffer;
            _playback = playback;
            _capture = capture;
        }
        catch
        {
            capture.Dispose();
            playback.Dispose();
            throw;
        }
    }

    public void Stop()
    {
        var capture = _capture;
        var playback = _playback;
        _capture = null;
        _playback = null;
        _buffer = null;

        if (capture is not null)
        {
            try { capture.StopRecording(); } catch { }
            capture.Dispose();
        }

        if (playback is not null)
        {
            try { playback.Stop(); } catch { }
            playback.Dispose();
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        Stop();
        _disposed = true;
    }
}

public sealed record AudioDevice(int DeviceNumber, string Name)
{
    public override string ToString() => Name;
}
