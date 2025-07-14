using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Optimize Range", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Optimizes the power range.")]
public class OptimizeRange : TestStep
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
            Log.Info($"Optimizing power range...");
            SignalAnalyzer.OptimizeRange();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Power range optimized successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to optimize power range: {ex.Message}");
        }
    }
}
