using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Acquisition", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the acquisition mode.")]
public class SetAcquisition : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Continuous (On) / Single (Off)")]
    public bool Continuous { get; set; } = false;

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting acquisition mode...");
            SignalAnalyzer.SetAcquisition(Continuous);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Acquisition mode set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set acquisition mode: {ex.Message}");
        }
    }
}
