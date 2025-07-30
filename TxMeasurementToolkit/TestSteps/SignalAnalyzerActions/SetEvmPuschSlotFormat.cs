using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH Slot Format", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH Slot Format.")]
public class SetEvmPuschSlotFormat : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Slot Format")]
    public string Format { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Set EVM PUSCH Slot Format to {Format}...");
            SignalAnalyzer.SetEvmPuschSlotFormat(Format);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH Slot Format set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Set EVM PUSCH Slot Format: {ex.Message}");
        }
    }
}