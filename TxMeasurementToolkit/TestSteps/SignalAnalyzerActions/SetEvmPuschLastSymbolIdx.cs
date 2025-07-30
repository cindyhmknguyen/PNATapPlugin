using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH Last Symbol Index", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH LastSymbolIndex.")]
public class SetEvmPuschLastSymbolIdx : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Last Symbol Index")]
    public int LastIdx { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH LastSymbolIndex to {LastIdx}...");
            SignalAnalyzer.SetEvmPuschLastSymbolIdx(LastIdx);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH LastSymbolIndex set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH LastSymbolIndex: {ex.Message}");
        }
    }
}