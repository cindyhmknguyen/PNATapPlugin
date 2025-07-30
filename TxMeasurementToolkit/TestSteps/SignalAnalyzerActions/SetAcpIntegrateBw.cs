using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set ACP Integration Bandwidth", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets integration bandwidths for ACP measurement.")]
public class SetAcpIntegrateBw : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Integration Bandwidths (Hz)")]
    public double[] OffsetFreq { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting ACP integration bandwidths: {string.Join(", ", OffsetFreq)}...");
            SignalAnalyzer.SetAcpIntegrateBw(OffsetFreq);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("ACP integration bandwidths set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set ACP integration bandwidths: {ex.Message}");
        }
    }
}
