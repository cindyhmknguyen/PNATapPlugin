using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH Transform Precoding Enabled", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH Transform Precoding.")]
public class SetEvmPuschTPrecodingEnabled : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Enable")]
    public bool TPrecodingEnable { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM PUSCH Transform Precoding to {TPrecodingEnable}...");
            SignalAnalyzer.SetEvmPuschTPrecodingEnabled(TPrecodingEnable);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Set EVM PUSCH Transform Precoding Enabled set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM PUSCH Transform Precoding Enabled: {ex.Message}");
        }
    }
}