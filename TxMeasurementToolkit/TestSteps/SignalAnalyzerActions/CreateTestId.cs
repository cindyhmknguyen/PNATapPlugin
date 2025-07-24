using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Create Test ID", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Creates a test ID based on frequency and power.")]
public class CreateTestId : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Frequency (Hz)")]
    public double Frequency { get; set; }

    [Display("Power (dBm)")]
    public double Power { get; set; }

    [Display("Test ID")]
    [Output]
    public string TestId { get; private set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Creating test ID...");
            SignalAnalyzer.CreateTestId(Frequency, Power, out string testId);
            TestId = testId;
            Log.Info($"Test ID created: {TestId}");
            UpgradeVerdict(Verdict.Pass);
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to create test ID: {ex.Message}");
        }
    }
}
