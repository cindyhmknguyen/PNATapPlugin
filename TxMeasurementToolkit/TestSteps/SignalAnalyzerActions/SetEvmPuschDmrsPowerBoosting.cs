using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH DMRS Power Boosting", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH DMRS Power Boosting.")]
public class SetEvmPuschDmrsPowerBoosting : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Power Boost Value")]
    public int Boost { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM PUSCH DMRS Power Boosting to {Boost}...");
            SignalAnalyzer.SetEvmPuschDmrsPowerBoosting(Boost);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH DMRS Power Boosting set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM PUSCH DMRS Power Boosting: {ex.Message}");
        }
    }
}