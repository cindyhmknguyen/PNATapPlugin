using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH Top Modulation Scheme", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH Top Modulation Scheme.")]
public class SetEvmPuschTopModScheme : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Top Modulation Scheme")]
    public string ModScheme { get; set; }


    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH TopModScheme to {ModScheme}...");
            SignalAnalyzer.SetEvmPuschTopModScheme(ModScheme);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH TopModScheme set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH TopModScheme: {ex.Message}");
        }
    }
}