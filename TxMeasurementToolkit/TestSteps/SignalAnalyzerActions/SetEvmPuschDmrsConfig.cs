using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH DMRS Configuration", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH DMRS Configuration.")]
public class SetEvmPuschDmrsConfig : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("DMRS Configuration")]
    public string Config { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM PUSCH DMRS Configuration to {Config}...");
            SignalAnalyzer.SetEvmPuschDmrsConfig(Config);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM PUSCH DMRS Configuration set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM PUSCH DMRS Configuration: {ex.Message}");
        }
    }
}