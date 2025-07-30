using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Measurement Offset", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the measurement offset for EVM.")]
public class SetEvmMeasurementOffset : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Measurement Offset Subframe")]
    public int Offset { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM measurement offset to {Offset}...");
            SignalAnalyzer.SetEvmMeasurementOffset(Offset);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM measurement offset set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM measurement offset: {ex.Message}");
        }
    }
}
