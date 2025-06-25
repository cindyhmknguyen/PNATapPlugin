using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Mode EVM", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets measurement mode to EVM.")]
public class SetModeEVM : TestStep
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
            Log.Info("Setting measurement mode to EVM...");
            SignalAnalyzer.SetModeEVM();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Measurement mode set to EVM successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set mode to EVM: {ex.Message}");
        }
    }
}
