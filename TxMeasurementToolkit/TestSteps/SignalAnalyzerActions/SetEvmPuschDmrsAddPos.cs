using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH DMRS Additional Position", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH DMRS Additional Position.")]
public class SetEvmPuschDmrsAddPos : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Additional Position")]
    public int AddPos { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM PUSCH DMRS Additional Position to {AddPos}...");
            SignalAnalyzer.SetEvmPuschDmrsAddPos(AddPos);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH DMRS Additional Position set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM PUSCH DMRS Additional Position: {ex.Message}");
        }
    }
}