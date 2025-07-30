//using OpenTap;
//using System;
//using TxMeasurementToolkit.Instruments.SignalAnalyzers;

//[Display("Signal Analyzer --> Set EVM Resource Block Length", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM RB length.")]
//public class SetEvmRbLength : TestStep
//{
//    [Display("Signal Analyzer")]
//    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

//    [Display("Resource Block Length")]
//    public int Len { get; set; }

//    public override void Run()
//    {
//        if (SignalAnalyzer == null)
//        {
//            Log.Error("No signal analyzer selected.");
//            return;
//        }

//        try
//        {
//            Log.Info($"Setting Set EVM RB Length to {Len}...");
//            SignalAnalyzer.SetEvmRbLength(Len);
//            UpgradeVerdict(Verdict.Pass);
//            Log.Info("Set EVM RB Length set successfully.");
//        }
//        catch (Exception ex)
//        {
//            UpgradeVerdict(Verdict.Error);
//            Log.Error($"Failed to set Set EVM RB Length: {ex.Message}");
//        }
//    }
//}