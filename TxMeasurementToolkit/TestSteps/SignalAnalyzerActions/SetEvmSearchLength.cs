using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Search Length", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the search length for EVM.")]
public class SetEvmSearchLength : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Search Length (s)")]
    public double SearchLength { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM search length to {SearchLength} seconds...");
            SignalAnalyzer.SetEvmSearchLength(SearchLength);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM search length set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM search length: {ex.Message}");
        }
    }
}
