//using TxMeasurementToolkit.Instruments.SignalAnalyzers;
//using OpenTap;
//using System;

//namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

//[Display("Signal Analyzer --> Configure Power Servo", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Configures power servo parameters.")]
//public class ConfigurePowerServo : TestStep
//{
//    [Display("Signal Analyzer")]
//    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

//    [Display("Target Power (dBm)")]
//    public double TargetPower { get; set; }

//    [Display("PA Gain (dB)")]
//    public double PaGain { get; set; }

//    [Display("Margin (dB)")]
//    public double Margin { get; set; }

//    [Display("Input Loss (dB)")]
//    public double InputLoss { get; set; }

//    [Display("Output Loss (dB)")]
//    public double OutputLoss { get; set; }

//    public override void Run()
//    {
//        if (SignalAnalyzer == null)
//        {
//            Log.Error("No signal analyzer selected.");
//            return;
//        }

//        try
//        {
//            Log.Info("Configuring power servo...");
//            SignalAnalyzer.ConfigurePowerServo(TargetPower, PaGain, Margin, InputLoss, OutputLoss);
//            UpgradeVerdict(Verdict.Pass);
//            Log.Info("Power servo configured successfully.");
//        }
//        catch (Exception ex)
//        {
//            UpgradeVerdict(Verdict.Error);
//            Log.Error($"Failed to configure power servo: {ex.Message}");
//        }
//    }
//}
