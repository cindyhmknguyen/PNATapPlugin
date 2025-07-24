using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Clear All Results", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Clears all measurement results.")]
public class ClearAllResults : TestStep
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
            Log.Info("Clearing all results...");
            SignalAnalyzer.ClearAllResults();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("All results cleared successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to clear results: {ex.Message}");
        }
    }
}
