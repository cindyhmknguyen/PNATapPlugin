using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Duplex Mode", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Set Duplex Mode.")]
public class SetDuplexMode : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Duplex Mode")]
    public string Dmode { get; set; }


    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Duplex Mode...");
            SignalAnalyzer.SetDuplexMode(Dmode);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set Duplex Mode successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to Set Duplex Mode: {ex.Message}");
        }
    }
}
