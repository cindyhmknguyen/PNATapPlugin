using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Power Servo Trigger Type", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the trigger type for power servo.")]
public class SetPowerServoTriggerType : TestStep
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
            Log.Info($"Setting Power Servo Trigger Type to {TriggerType}...");
            SignalAnalyzer.SetPowerServoTriggerType(TriggerType);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Trigger type set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set trigger type: {ex.Message}");
        }
    }
}
