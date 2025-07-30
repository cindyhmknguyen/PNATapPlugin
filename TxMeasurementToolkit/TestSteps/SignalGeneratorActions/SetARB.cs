using TxMeasurementToolkit.Instruments.SignalGenerators;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalGeneratorActions;

[Display("Signal Generator --> Set ARB State", Group: "TxMeasurementToolkit/TestSteps/SignalGeneratorActions", Description: "Turn the ARB state on or off.")]
public class SetARB : TestStep
{
    [Display("Signal Generator")]
    public BaseClassScpiSignalGenerator SignalGenerator { get; set; }

    [Display("ARB State")]
    public bool Arb { get; set; } = false;

    public override void Run()
    {
        if (SignalGenerator == null)
        {
            Log.Error("No signal generator selected.");
            return;
        }

        try
        {
            Log.Info($"Setting the ARB state...");
            SignalGenerator.SetARB(Arb);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("ARB state set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set the ARB state: {ex.Message}");
        }
    }
}
