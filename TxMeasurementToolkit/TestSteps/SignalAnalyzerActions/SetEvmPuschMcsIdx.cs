using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH MCS Index", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH MCS Index.")]
public class SetEvmPuschMcsIdx : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("MCS Index")]
    public int McsIdx { get; set; }


    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH MCS Index to {McsIdx}...");
            SignalAnalyzer.SetEvmPuschMcsIdx(McsIdx);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH MCS Index set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH MCS Index: {ex.Message}");
        }
    }
}