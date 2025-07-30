using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Trigger Type", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the trigger type for EVM measurement.")]
public class SetEvmTriggerType : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Trigger Type")]
    public ReceiverAcquisitionTrigger TriggerType { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM trigger type to {TriggerType}...");
            SignalAnalyzer.SetEvmTriggerType(TriggerType);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM trigger type set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM trigger type: {ex.Message}");
        }
    }
}
