using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Measurement Interval", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the measurement interval for EVM.")]
public class SetEvmMeasurementInterval : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Measurement Interval Subframe")]
    public int Interval { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM measurement interval to {Interval}...");
            SignalAnalyzer.SetEvmMeasurementInterval(Interval);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM measurement interval set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM measurement interval: {ex.Message}");
        }
    }
}
