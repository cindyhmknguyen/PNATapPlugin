using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH RNTI", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH RNTI.")]
public class SetEvmPuschRnti : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("C-RNTI")]
    public int Rnti { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM PUSCH RNTI to {Rnti}...");
            SignalAnalyzer.SetEvmPuschRnti(Rnti);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH RNTI set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM PUSCH RNTI: {ex.Message}");
        }
    }
}