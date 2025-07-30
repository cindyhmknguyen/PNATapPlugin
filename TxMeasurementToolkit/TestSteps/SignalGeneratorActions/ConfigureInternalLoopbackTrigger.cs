using TxMeasurementToolkit.Instruments.SignalGenerators;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalGeneratorActions;

[Display("Signal Generator --> Configure Internal Loopback Trigger", Group: "TxMeasurementToolkit/TestSteps/SignalGeneratorActions", Description: "Configure Internal Loopback Trigger.")]
public class ConfigureInternalLoopbackTrigger : TestStep
{
    [Display("Signal Generator")]
    public BaseClassScpiSignalGenerator SignalGenerator { get; set; }

    [Display("Enable")]
    public bool Enable { get; set; }

    [Display("Trigger Delay (s)")]
    public double TriggerDelay { get; set; }


    public override void Run()
    {
        if (SignalGenerator == null)
        {
            Log.Error("No signal generator selected.");
            return;
        }

        try
        {
            Log.Info($"Configuring Internal Loopback Trigger...");
            SignalGenerator.ConfigureInternalLoopbackTrigger(Enable, TriggerDelay);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Configured Internal Loopback Trigger successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to Configure Internal Loopback Trigger: {ex.Message}");
        }
    }
}
