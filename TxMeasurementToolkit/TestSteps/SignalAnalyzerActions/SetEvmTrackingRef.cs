using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Tracking Reference", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM Tracking Ref.")]
public class SetEvmTrackingRef : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Tracking Reference")]
    public string Track { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM Tracking Ref to {Track}...");
            SignalAnalyzer.SetEvmTrackingRef(Track);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM Tracking Ref set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM Tracking Ref: {ex.Message}");
        }
    }
}