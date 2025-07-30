//using TxMeasurementToolkit.Instruments.SignalAnalyzers;
//using OpenTap;
//using System;

//namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

//[Display("Signal Analyzer --> Start", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Starts the test with the specified test ID.")]
//public class Start : TestStep
//{
//    [Display("Signal Analyzer")]
//    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

//    [Display("Test ID")]
//    public string TestId { get; set; } = "DefaultTestId";

//    public override void Run()
//    {
//        if (SignalAnalyzer == null)
//        {
//            Log.Error("No signal analyzer selected.");
//            return;
//        }

//        try
//        {
//            Log.Info($"Starting test with ID: {TestId}...");
//            SignalAnalyzer.Start(TestId);
//            UpgradeVerdict(Verdict.Pass);
//            Log.Info("Test started successfully.");
//        }
//        catch (Exception ex)
//        {
//            UpgradeVerdict(Verdict.Error);
//            Log.Error($"Failed to start test: {ex.Message}");
//        }
//    }
//}
