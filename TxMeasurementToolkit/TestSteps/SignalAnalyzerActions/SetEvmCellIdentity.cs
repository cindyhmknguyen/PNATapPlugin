using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Cell Identity", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM Cell Identity.")]
public class SetEvmCellIdentity : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Cell Identity")]
    public int Identity { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM Cell Identity to {Identity}...");
            SignalAnalyzer.SetEvmCellIdentity(Identity);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM Cell Identity set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM Cell Identity: {ex.Message}");
        }
    }
}
