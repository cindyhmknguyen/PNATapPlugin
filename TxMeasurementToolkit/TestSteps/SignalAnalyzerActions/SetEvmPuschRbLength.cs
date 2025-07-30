using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH Resource Block Length", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH RB Length.")]
public class SetEvmPuschRbLength : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Resource Block Length")]
    public string RbLen { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH RB Length to {RbLen}...");
            SignalAnalyzer.SetEvmPuschRbLength(RbLen);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH RB Length set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH RB Length: {ex.Message}");
        }
    }
}