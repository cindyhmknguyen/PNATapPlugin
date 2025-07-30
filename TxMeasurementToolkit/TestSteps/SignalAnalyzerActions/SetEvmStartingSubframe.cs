using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Starting Subframe", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the starting subframe for EVM.")]
public class SetEvmStartingSubframe : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Starting Subframe")]
    public int Subframe { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM starting subframe to {Subframe}...");
            SignalAnalyzer.SetEvmStartingSubframe(Subframe);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM starting subframe set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM starting subframe: {ex.Message}");
        }
    }
}
