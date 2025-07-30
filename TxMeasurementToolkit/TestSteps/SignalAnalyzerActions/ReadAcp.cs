using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Read ACP", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Reads adjacent channel power (ACP) results.")]
public class ReadAcp : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Test ID")]
    public string TestId { get; set; } = "DefaultTestId";

    [Display("ACP")]
    [Output]
    public double[] Acp { get; private set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Reading ACP results for Test ID: {TestId}...");
            SignalAnalyzer.ReadAcp(out double[] acp, TestId);
            Acp = acp;
            Log.Info($"ACP values: {string.Join(", ", Acp)}");
            UpgradeVerdict(Verdict.Pass);
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to read ACP: {ex.Message}");
        }
    }
}
