using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Mode", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets measurement mode.")]
public class SetMode : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Mode")]
    public MeasureModes Mode { get; set; } = MeasureModes.CHP;

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting measurement mode to {Mode}...");
            SignalAnalyzer.SetMode(Mode);
            UpgradeVerdict(Verdict.Pass);
            Log.Info($"Measurement mode set to {Mode} successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set mode to {Mode}: {ex.Message}");
        }
    }
}
