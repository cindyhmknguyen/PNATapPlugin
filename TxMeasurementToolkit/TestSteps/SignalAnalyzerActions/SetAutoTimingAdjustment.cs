using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Auto Timing Adjustment", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Set Auto Timing Adjustment.")]
public class SetAutoTimingAdjustment : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Enable")]
    public bool Enable { get; set; }


    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Auto Timing Adjustment...");
            SignalAnalyzer.SetAutoTimingAdjustment(Enable);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set Auto Timing Adjustment successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to Set Auto Timing Adjustment: {ex.Message}");
        }
    }
}
