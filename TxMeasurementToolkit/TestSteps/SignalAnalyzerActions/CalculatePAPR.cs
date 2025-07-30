using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Calculate PAPR", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Calculates PAPR from RMS power.")]
public class CalculatePAPR : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("RMS Power (dBm)")]
    public double Rms { get; set; }

    [Display("PAPR (dB)")]
    [Output]
    public double PAPR { get; private set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Calculating PAPR from RMS power: {Rms} dBm...");
            SignalAnalyzer.CalculatePAPR(Rms, out double papr);
            PAPR = papr;
            Log.Info($"Calculated PAPR: {PAPR} dB");
            UpgradeVerdict(Verdict.Pass);
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to calculate PAPR: {ex.Message}");
        }
    }
}
