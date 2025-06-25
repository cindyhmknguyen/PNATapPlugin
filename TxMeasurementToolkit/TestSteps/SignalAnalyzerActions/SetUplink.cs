using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Uplink", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the direction to Uplink.")]
public class SetUplink : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Setting the direction to Uplink...");
            SignalAnalyzer.SetUplink();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Direction set to Uplink successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set the direction to Uplink: {ex.Message}");
        }
    }
}
