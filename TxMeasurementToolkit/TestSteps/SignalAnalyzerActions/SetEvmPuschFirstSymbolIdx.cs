using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH First Symbol Index", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH FirstSymbolIndex.")]
public class SetEvmPuschFirstSymbolIdx : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("First Symbol Index")]
    public int FirstIdx { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH FirstSymbolIndex to {FirstIdx}...");
            SignalAnalyzer.SetEvmPuschFirstSymbolIdx(FirstIdx);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH FirstSymbolIndex set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH FirstSymbolIndex: {ex.Message}");
        }
    }
}