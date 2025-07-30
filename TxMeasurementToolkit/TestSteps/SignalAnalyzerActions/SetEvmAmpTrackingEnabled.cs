using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Amplitude Tracking Enabled", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM AmpTracking Enabled.")]
public class SetEvmAmpTrackingEnabled : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Enable")]
    public bool Enable { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM AmpTracking Enabled to {Enable}...");
            SignalAnalyzer.SetEvmAmpTrackingEnabled(Enable);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM AmpTracking Enabled set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM AmpTracking Enabled: {ex.Message}");
        }
    }
}