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
        
        string mode = SignalAnalyzer.GetMode();
        try
        {
            Log.Info($"Measuring {mode}...");
            double[] result = SignalAnalyzer.Measure();
            if (mode == "CHP")
            {
                Results.Publish("CHP", ["Input Frequency(Mhz)", "Input Power(dBm)", "Channel Power(dBm/100MHz)", "PSD(dBm/Hz)"], FrequencyMHz.Value, PowerDbm.Value, result[0], result[1]);
                //Results.Publish("CHP Measurement", ["Channel Power", "PSD"], result[0], result[1]);
                //Results.Publish("Power Measurement", ["PSD"], power[1]);
                UpgradeVerdict(Verdict.Pass);
                Log.Info($"{mode} measured successfully: {result[0]},{result[1]}");
            } else if (mode == "EVM")
            {
                Results.Publish("EVM", ["Input Frequency(Mhz)", "Input Power(dBm)", "PUSCH EVM(%)", "PUSCH DMRS EVM(%)"], FrequencyMHz.Value, PowerDbm.Value, result[0], result[3]);
                //Results.Publish("EVM Measurement", ["PUSCH EVM", "PUSCH DMRS EVM"], result[0], result[3]);
                UpgradeVerdict(Verdict.Pass);
                Log.Info($"{mode} measured successfully: {result[0]},{result[3]}");
            } else
            {
                UpgradeVerdict(Verdict.Pass);
                Log.Info($"{mode} does not have measurements.");
            }
                
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to measure {mode}: {ex.Message}");
        }
    }
}
