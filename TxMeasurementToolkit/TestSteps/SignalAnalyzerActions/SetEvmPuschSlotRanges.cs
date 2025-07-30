using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH Slot Ranges", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH Slot Ranges.")]
public class SetEvmPuschSlotRanges : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Slot Ranges")]
    public string Ranges { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH Slot Ranges to {Ranges}...");
            SignalAnalyzer.SetEvmPuschSlotRanges(Ranges);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH Slot Ranges set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH Slot Ranges: {ex.Message}");
        }
    }
}