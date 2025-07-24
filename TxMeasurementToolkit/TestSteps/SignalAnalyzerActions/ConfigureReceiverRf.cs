using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;
using InputPort = TxMeasurementToolkit.Instruments.SignalAnalyzers.InputPort;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Configure Receiver RF", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Configures the receiver RF settings.")]
public class ConfigureReceiverRf : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Frequency (Hz)")]
    public double Frequency { get; set; }

    [Display("Power (dBm)")]
    public double Power { get; set; }

    [Display("PAPR (dB)")]
    public double PAPR { get; set; } = 0.0;

    [Display("Input Port")]
    public InputPort Port { get; set; } = InputPort.RfIn;

    [Display("Input Terminated")]
    public bool InputTerminated { get; set; } = false;

    [Display("Mixer Level Offset (dB)")]
    public double MixerLevelOffset { get; set; } = 0.0;

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Configuring receiver RF...");
            SignalAnalyzer.ConfigureReceiverRf(Frequency, Power, PAPR, Port, InputTerminated, MixerLevelOffset);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Receiver RF configured successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to configure receiver RF: {ex.Message}");
        }
    }
}
