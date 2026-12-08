using System.Windows;
using NovaVoice.Audio;

namespace NovaVoice;

public partial class MainWindow : Window
{
    private readonly AudioEngine _engine = new();

    public MainWindow()
    {
        InitializeComponent();
        RefreshDevices();
        Closed += (_, _) => _engine.Dispose();
    }

    private void RefreshDevices()
    {
        InputDevices.ItemsSource = AudioEngine.GetInputDevices();
        OutputDevices.ItemsSource = AudioEngine.GetOutputDevices();
        if (InputDevices.Items.Count > 0) InputDevices.SelectedIndex = 0;
        if (OutputDevices.Items.Count > 0) OutputDevices.SelectedIndex = 0;

        StatusText.Text = InputDevices.Items.Count == 0 || OutputDevices.Items.Count == 0
            ? "No compatible MME audio devices found. Check Windows sound settings."
            : $"Found {InputDevices.Items.Count} input(s) and {OutputDevices.Items.Count} output(s).";
    }

    private void StartButton_OnClick(object sender, RoutedEventArgs e)
    {
        if (InputDevices.SelectedItem is not AudioDevice input ||
            OutputDevices.SelectedItem is not AudioDevice output)
        {
            StatusText.Text = "Select both a microphone and an output device.";
            return;
        }

        try
        {
            _engine.InputGain = (float)(GainSlider.Value / 100d);
            _engine.Start(input.DeviceNumber, output.DeviceNumber);
            StartButton.IsEnabled = false;
            StopButton.IsEnabled = true;
            InputDevices.IsEnabled = false;
            OutputDevices.IsEnabled = false;
            StatusText.Text = $"Monitoring {input.Name} → {output.Name}";
        }
        catch (Exception ex)
        {
            _engine.Stop();
            StatusText.Text = $"Could not start audio: {ex.Message}";
        }
    }

    private void StopButton_OnClick(object sender, RoutedEventArgs e) => StopMonitoring();

    private void StopMonitoring()
    {
        _engine.Stop();
        StartButton.IsEnabled = true;
        StopButton.IsEnabled = false;
        InputDevices.IsEnabled = true;
        OutputDevices.IsEnabled = true;
        StatusText.Text = "Stopped.";
    }

    private void RefreshButton_OnClick(object sender, RoutedEventArgs e)
    {
        StopMonitoring();
        RefreshDevices();
    }

    private void GainSlider_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (GainValue is not null)
            GainValue.Text = $"{GainSlider.Value:0}%";
        if (_engine is not null)
            _engine.InputGain = (float)(GainSlider.Value / 100d);
    }
}
