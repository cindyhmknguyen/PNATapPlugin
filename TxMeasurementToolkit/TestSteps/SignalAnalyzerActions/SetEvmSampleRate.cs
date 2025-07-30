using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Sample Rate", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the sample rate for EVM measurement.")]
public class SetEvmSampleRate : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Sample Rate (MHz)")]
    public double SampleRate { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM sample rate to {SampleRate} MHz...");
            SignalAnalyzer.SetEvmSampleRate(SampleRate);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM sample rate set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM sample rate: {ex.Message}");
        }
    }
}
