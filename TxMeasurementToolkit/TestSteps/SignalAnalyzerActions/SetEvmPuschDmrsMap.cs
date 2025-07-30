using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH DMRS Mapping", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH DMRS Mapping.")]
public class SetEvmPuschDmrsMap : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("DMRS Mapping")]
    public string Map { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH DMRS Mapping to {Map}...");
            SignalAnalyzer.SetEvmPuschDmrsMap(Map);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH DMRS Mapping set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH DMRS Mapping: {ex.Message}");
        }
    }
}