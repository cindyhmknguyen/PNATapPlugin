using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Trigger Holdoff", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Set Trigger Holdoff.")]
public class SetTriggerHoldoff : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Holdoff Time (s)")]
    public double Time { get; set; }

    [Display("Holdoff State")]
    public bool Enable { get; set; }

    [Display("Holdoff Type")]
    public string Type { get; set; }


    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Trigger Holdoff...");
            SignalAnalyzer.SetTriggerHoldoff(Time, Enable, Type);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set Trigger Holdoff successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to Set Trigger Holdoff: {ex.Message}");
        }
    }
}
