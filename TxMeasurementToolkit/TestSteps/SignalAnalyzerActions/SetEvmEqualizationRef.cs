using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Equalization Ref", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the Equalization Ref.")]
public class SetEvmEqualizationRef : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Equalizer Training Mode")]
    public string Eq { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting Equalizer Training mode to {Eq}...");
            SignalAnalyzer.SetEvmEqualizationRef(Eq);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Equalizer Training mode set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set Equalizer Training mode: {ex.Message}");
        }
    }
}