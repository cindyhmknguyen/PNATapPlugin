using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Frequency Offset", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM frequency offset.")]
public class SetEvmFreqOffset : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Frequency Offset (Hz)")]
    public double Offset { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM frequency offset to {Offset} Hz...");
            SignalAnalyzer.SetEvmFreqOffset(Offset);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM frequency offset set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM frequency offset: {ex.Message}");
        }
    }
}
