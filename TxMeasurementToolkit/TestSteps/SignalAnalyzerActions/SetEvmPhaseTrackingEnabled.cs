using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Phase Tracking Enabled", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PhaseTracking Enabled.")]
public class SetEvmPhaseTrackingEnabled : TestStep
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
            Log.Info($"Setting EVM PhaseTracking Enabled to {Enable}...");
            SignalAnalyzer.SetEvmPhaseTrackingEnabled(Enable);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM PhaseTracking Enabled set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM PhaseTracking Enabled: {ex.Message}");
        }
    }
}