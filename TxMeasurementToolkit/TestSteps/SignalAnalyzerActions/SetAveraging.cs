using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Averaging", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets averaging and average count.")]
public class SetAveraging : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Averaging")]
    public bool Averaging { get; set; } = false;

    [Display("Average Count")]
    public int Count { get; set; } = 10;

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting averaging...");
            SignalAnalyzer.SetAveraging(Averaging, Count);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Averaging set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set averaging: {ex.Message}");
        }
    }
}
