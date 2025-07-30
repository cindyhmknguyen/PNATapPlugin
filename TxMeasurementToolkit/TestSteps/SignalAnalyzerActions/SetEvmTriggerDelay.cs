using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Trigger Delay", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the trigger delay for EVM measurement.")]
public class SetEvmTriggerDelay : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Trigger Delay (s)")]
    public double TriggerDelay { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM trigger delay to {TriggerDelay} seconds...");
            SignalAnalyzer.SetEvmTriggerDelay(TriggerDelay);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM trigger delay set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM trigger delay: {ex.Message}");
        }
    }
}
