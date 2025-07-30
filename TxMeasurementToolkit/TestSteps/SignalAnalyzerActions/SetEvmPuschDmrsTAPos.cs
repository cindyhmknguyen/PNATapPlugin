using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH DMRS Type A Position", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH DMRS TypeA Position.")]
public class SetEvmPuschDmrsTAPos : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Type A Position")]
    public int TAPos { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM PUSCH DMRS TypeA Position to {TAPos}...");
            SignalAnalyzer.SetEvmPuschDmrsTAPos(TAPos);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH DMRS TypeA Position set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM PUSCH DMRS TypeA Position: {ex.Message}");
        }
    }
}