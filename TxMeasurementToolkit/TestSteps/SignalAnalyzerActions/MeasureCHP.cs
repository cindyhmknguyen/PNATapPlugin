using OpenTap;
using System;
using System.Collections.Generic;
using TxMeasurementToolkit.Instruments.PowerSensors;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Measure CHP", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Measures the channel power.")]
public class MeasureCHP : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Measuring channel power...");
            double[] power = SignalAnalyzer.MeasureCHP();
            Results.Publish("Channel Power Measurement", ["Channel Power", "PSD"], power[0], power[1]);
            //Results.Publish("Power Measurement", ["PSD"], power[1]);
            UpgradeVerdict(Verdict.Pass);
            Log.Info($"Channel power measured successfully: {power[0]},{power[1]}");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to measure channel power: {ex.Message}");
        }
    }
}
