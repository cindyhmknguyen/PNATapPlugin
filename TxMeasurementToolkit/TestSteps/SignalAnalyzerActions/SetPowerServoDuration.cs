//using TxMeasurementToolkit.Instruments.SignalAnalyzers;
//using OpenTap;
//using System;

//namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

//[Display("Signal Analyzer --> Set Power Servo Duration", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the duration for power servo.")]
//public class SetPowerServoDuration : TestStep
//{
//    [Display("Signal Analyzer")]
//    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

//    [Display("Duration (s)")]
//    public double Duration { get; set; }

//    public override void Run()
//    {
//        if (SignalAnalyzer == null)
//        {
//            Log.Error("No signal analyzer selected.");
//            return;
//        }

//        try
//        {
//            Log.Info($"Setting Power Servo Duration to {Duration} seconds...");
//            SignalAnalyzer.SetPowerServoDuration(Duration);
//            UpgradeVerdict(Verdict.Pass);
//            Log.Info("Power Servo Duration set successfully.");
//        }
//        catch (Exception ex)
//        {
//            UpgradeVerdict(Verdict.Error);
//            Log.Error($"Failed to set duration: {ex.Message}");
//        }
//    }
//}
