using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH MCS Table Name", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH MCS Table Name.")]
public class SetEvmPuschMcsTableName : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("MCS Table Name")]
    public string TableName { get; set; }


    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH MCS Table Name to {TableName}...");
            SignalAnalyzer.SetEvmPuschMcsTableName(TableName);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH MCS Table Name set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH MCS Table Name: {ex.Message}");
        }
    }
}