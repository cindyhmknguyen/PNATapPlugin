using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set PUSCH Auto Detect", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the Set PUSCH Auto Detect.")]
public class SetPUSCHAutoDetect : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("PUSCH Auto Detect")]
    public bool Auto { get; set; } = false;

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting PUSCH Auto Detect...");
            SignalAnalyzer.SetPUSCHAutoDetect(Auto);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("PUSCH Auto Detect set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set PUSCH Auto Detect: {ex.Message}");
        }
    }
}
