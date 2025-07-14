using OpenTap;
using System;
using System.Collections.Generic;
using TxMeasurementToolkit.Instruments.PowerSensors;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Measure", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Measures the output.")]
public class Measure : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Input Frequency")]
    public Input<double> FrequencyMHz { get; set; } = new Input<double>();

    [Display("Input Power")]
    public Input<double> PowerDbm { get; set; } = new Input<double>();

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        MeasureModes mode = SignalAnalyzer.GetMode();
        try
        {
            Log.Info($"Measuring {mode}...");
            Results result = SignalAnalyzer.Measure();

            switch (mode)
            {
                case MeasureModes.CHP:
                    {
                        Results.Publish("CHP", result.Columns, FrequencyMHz.Value, PowerDbm.Value, result.CHPResult.CHP, result.CHPResult.PSD);
                        //Results.Publish("CHP Measurement", ["Channel Power", "PSD"], result[0], result[1]);
                        //Results.Publish("Power Measurement", ["PSD"], power[1]);
                        UpgradeVerdict(Verdict.Pass);
                        Log.Info($"{mode} measured successfully.");
                        break;
                    }
                case MeasureModes.EVM:
                    {
                        Results.Publish("EVM", result.Columns, FrequencyMHz.Value, PowerDbm.Value, result.EVMResult.PUSCH, result.EVMResult.DMRS);
                        //Results.Publish("EVM Measurement", ["PUSCH EVM", "PUSCH DMRS EVM"], result[0], result[3]);
                        UpgradeVerdict(Verdict.Pass);
                        Log.Info($"{mode} measured successfully.");
                        break;
                    }
                default:
                    {
                        UpgradeVerdict(Verdict.Pass);
                        Log.Info($"{mode} does not have measurements.");
                        break;
                    }
            }
                
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to measure {mode}: {ex.Message}");
        }
    }
}
