using System.Buffers.Binary;

namespace NovaVoice.Audio;

/// <summary>Applies a bounded linear gain to signed 16-bit little-endian PCM samples.</summary>
public static class PcmGain
{
    public static void Apply(Span<byte> pcm16, float gain)
    {
        if (!float.IsFinite(gain) || gain < 0f || gain > 4f)
            throw new ArgumentOutOfRangeException(nameof(gain), "Gain must be between 0 and 4.");

        var sampleBytes = pcm16.Length - (pcm16.Length % sizeof(short));
        for (var offset = 0; offset < sampleBytes; offset += sizeof(short))
        {
            var sample = BinaryPrimitives.ReadInt16LittleEndian(pcm16.Slice(offset, sizeof(short)));
            var scaled = (int)MathF.Round(sample * gain);
            BinaryPrimitives.WriteInt16LittleEndian(
                pcm16.Slice(offset, sizeof(short)),
                (short)Math.Clamp(scaled, short.MinValue, short.MaxValue));
        }
    }
}
