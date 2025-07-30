using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set ACP Offset Frequencies", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets offset frequencies for ACP measurement.")]
public class SetAcpOffsetFreq : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Offset Frequencies (Hz)")]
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
            Log.Info($"Setting ACP offset frequencies: {string.Join(", ", OffsetFreq)}...");
            SignalAnalyzer.SetAcpOffsetFreq(OffsetFreq);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("ACP offset frequencies set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set ACP offset frequencies: {ex.Message}");
        }
    }
}
