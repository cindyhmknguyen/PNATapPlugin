using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Apply Preset", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Applies preset.")]
public class ApplyPreset : TestStep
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
            Log.Info("Applying preset...");
            SignalAnalyzer.ApplyPreset();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Preset applied successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to apply preset: {ex.Message}");
        }
    }
}
