using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Power Servo Filter Bandwidth", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the filter bandwidth for power servo.")]
public class SetPowerServoFilterBw : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Filter Bandwidth (Hz)")]
    public double FilterBw { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Power Servo Filter Bandwidth to {FilterBw} Hz...");
            SignalAnalyzer.SetPowerServoFilterBw(FilterBw);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Filter bandwidth set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set filter bandwidth: {ex.Message}");
        }
    }
}
