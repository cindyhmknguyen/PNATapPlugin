using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set ACP Average Number", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the number of averages for ACP measurement.")]
public class SetAcpAvgNumber : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Average Count")]
    public int Avg { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting ACP average number to {Avg}...");
            SignalAnalyzer.SetAcpAvgNumber(Avg);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("ACP average number set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set ACP average number: {ex.Message}");
        }
    }
}
