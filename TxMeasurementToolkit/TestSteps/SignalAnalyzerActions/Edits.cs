//using TxMeasurementToolkit.Instruments.SignalAnalyzers;
//using OpenTap;
//using System;

//namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

//[Display("Signal Analyzer --> EDITS", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Temp EDITS.")]
//public class Edits : TestStep
//{
//    [Display("Signal Analyzer")]
//    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

//    public override void Run()
//    {
//        if (SignalAnalyzer == null)
//        {
//            Log.Error("No signal analyzer selected.");
//            return;
//        }

//        try
//        {
//            Log.Info("EDITS...");
//            SignalAnalyzer.Edits();
//            UpgradeVerdict(Verdict.Pass);
//            Log.Info("EDITS done successfully.");
//        }
//        catch (Exception ex)
//        {
//            UpgradeVerdict(Verdict.Error);
//            Log.Error($"Failed to EDITS: {ex.Message}");
//        }
//    }
//}
