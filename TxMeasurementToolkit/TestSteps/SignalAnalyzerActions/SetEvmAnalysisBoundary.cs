using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Analysis Boundary", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the analysis boundary for EVM measurement.")]
public class SetEvmAnalysisBoundary : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Analysis Boundary")]
    public string AnalysisBoundary { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM analysis boundary to '{AnalysisBoundary}'...");
            SignalAnalyzer.SetEvmAnalysisBoundary(AnalysisBoundary);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM analysis boundary set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM analysis boundary: {ex.Message}");
        }
    }
}
