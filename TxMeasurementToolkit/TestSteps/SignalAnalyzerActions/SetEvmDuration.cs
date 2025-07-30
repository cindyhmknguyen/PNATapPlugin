using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Duration", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the duration for EVM measurement.")]
public class SetEvmDuration : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Duration (s)")]
    public double Duration { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM duration to {Duration} seconds...");
            SignalAnalyzer.SetEvmDuration(Duration);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM duration set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM duration: {ex.Message}");
        }
    }
}
