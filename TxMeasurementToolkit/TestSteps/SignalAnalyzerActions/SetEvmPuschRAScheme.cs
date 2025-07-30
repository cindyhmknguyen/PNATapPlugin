using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH Resource Allocation Scheme", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH RA Scheme.")]
public class SetEvmPuschRAScheme : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Resource Allocation Scheme")]
    public string RAScheme { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH RA Scheme to {RAScheme}...");
            SignalAnalyzer.SetEvmPuschRAScheme(RAScheme);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH RA Scheme set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH RA Scheme: {ex.Message}");
        }
    }
}