using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Power Servo Sample Rate", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the sample rate for power servo.")]
public class SetPowerServoSampleRate : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Sample Rate (MHz)")]
    public double SampleRate { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Power Servo Sample Rate to {SampleRate} MHz...");
            SignalAnalyzer.SetPowerServoSampleRate(SampleRate);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Power Servo Sample Rate set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set sample rate: {ex.Message}");
        }
    }
}
