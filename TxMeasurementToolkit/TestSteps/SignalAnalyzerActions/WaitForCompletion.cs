using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Wait For Completion", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Waits for the test to complete.")]
public class WaitForCompletion : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Timeout (s)")]
    public int Timeout { get; set; } = 2000;

    [Output]
    public bool Completed { get; private set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Waiting for completion (timeout: {Timeout} s)...");
            Completed = SignalAnalyzer.WaitForCompletion(Timeout);
            Log.Info($"Test completion status: {Completed}");
            UpgradeVerdict(Completed ? Verdict.Pass : Verdict.Fail);
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to wait for completion: {ex.Message}");
        }
    }
}
