using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Frame Trigger", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Set Frame Trigger.")]
public class SetFrameTrigger : TestStep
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
            Log.Info($"Setting Frame Trigger...");
            SignalAnalyzer.SetFrameTrigger(Enable);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set Frame Trigger successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to Set Frame Trigger: {ex.Message}");
        }
    }
}
