using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Bandwidth", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the bandwidth for EVM.")]
public class SetEvmBw : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Bandwidth (MHz)")]
    public string Bandwidth { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM bandwidth to '{Bandwidth}'...");
            SignalAnalyzer.SetEvmBw(Bandwidth);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM bandwidth set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM bandwidth: {ex.Message}");
        }
    }
}
