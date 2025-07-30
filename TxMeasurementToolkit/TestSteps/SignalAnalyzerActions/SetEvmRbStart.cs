//using OpenTap;
//using System;
//using TxMeasurementToolkit.Instruments.SignalAnalyzers;

//[Display("Signal Analyzer --> Set EVM Resource Block Start", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM RB Start.")]
//public class SetEvmRbStart : TestStep
//{
//    [Display("Signal Analyzer")]
//    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

//    [Display("Resource Block Start")]
//    public int Start { get; set; }

//    public override void Run()
//    {
//        if (SignalAnalyzer == null)
//        {
//            Log.Error("No signal analyzer selected.");
//            return;
//        }

//        try
//        {
//            Log.Info($"Setting Set EVM RB Start to {Start}...");
//            SignalAnalyzer.SetEvmRbStart(Start);
//            UpgradeVerdict(Verdict.Pass);
//            Log.Info("Set EVM RB Start set successfully.");
//        }
//        catch (Exception ex)
//        {
//            UpgradeVerdict(Verdict.Error);
//            Log.Error($"Failed to set Set EVM RB Start: {ex.Message}");
//        }
//    }
//}