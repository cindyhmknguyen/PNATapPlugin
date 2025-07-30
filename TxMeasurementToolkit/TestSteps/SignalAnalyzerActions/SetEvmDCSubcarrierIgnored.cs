using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM DC Subcarrier Ignored", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM DCSubcarrierIgnored.")]
public class SetEvmDCSubcarrierIgnored : TestStep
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
            Log.Info($"Setting EVM DCSubcarrierIgnored to {Enable}...");
            SignalAnalyzer.SetEvmDCSubcarrierIgnored(Enable);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM DCSubcarrierIgnored set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM DCSubcarrierIgnored: {ex.Message}");
        }
    }
}