using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Bandwidth", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the bandwidth.")]
public class SetBandwidth : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Bandwidth (MHz)")]
    public double Bandwidth { get; set; } = 0;

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting bandwidth to {Bandwidth} MHz...");
            SignalAnalyzer.SetBandwidth(Bandwidth);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Bandwidth set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set bandwidth: {ex.Message}");
        }
    }
}
