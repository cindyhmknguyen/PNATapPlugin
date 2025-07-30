using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Result Length", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the result length for EVM.")]
public class SetEvmResultLength : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Result Length")]
    public int Length { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM result length to {Length}...");
            SignalAnalyzer.SetEvmResultLength(Length);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM result length set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM result length: {ex.Message}");
        }
    }
}
