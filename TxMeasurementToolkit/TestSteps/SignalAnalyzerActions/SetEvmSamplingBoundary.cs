//using OpenTap;
//using System;
//using TxMeasurementToolkit.Instruments.SignalAnalyzers;

//[Display("Signal Analyzer --> Set EVM Sampling Boundary", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the sampling boundary for EVM.")]
//public class SetEvmSamplingBoundary : TestStep
//{
//    [Display("Signal Analyzer")]
//    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

//    [Display("Sampling Boundary")]
//    public string SamplingBoundary { get; set; }

//    public override void Run()
//    {
//        if (SignalAnalyzer == null)
//        {
//            Log.Error("No signal analyzer selected.");
//            return;
//        }

//        try
//        {
//            Log.Info($"Setting EVM sampling boundary to '{SamplingBoundary}'...");
//            SignalAnalyzer.SetEvmSamplingBoundary(SamplingBoundary);
//            UpgradeVerdict(Verdict.Pass);
//            Log.Info("EVM sampling boundary set successfully.");
//        }
//        catch (Exception ex)
//        {
//            UpgradeVerdict(Verdict.Error);
//            Log.Error($"Failed to set EVM sampling boundary: {ex.Message}");
//        }
//    }
//}
