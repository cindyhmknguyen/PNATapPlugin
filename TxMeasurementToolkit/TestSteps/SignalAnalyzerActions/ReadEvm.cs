using OpenTap;
using System;
using System.Collections.Generic;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Read EVM", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Reads EVM results.")]
public class ReadEvm : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Test ID")]
    public string TestId { get; set; } = "DefaultTestId";

    [Display("Input Frequency (MHz)")]
    public double FrequencyMHz { get; set; } = 1000;

    [Display("Input Power (dBm)")]
    public double PowerDbm { get; set; } = 0;

    [Display("EVM")]
    [Output]
    public double[] Evm { get; private set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Reading EVM results for Test ID: {TestId}...");
            
            SignalAnalyzer.ReadEvm(out double[] evm, TestId);
            Evm = evm;
            Log.Info($"EVM results: {string.Join(", ", Evm)}");

            Results.Publish("EVM", new List<string> { "Input Frequency(Mhz)", "Input Power(dBm)", "PUSCH EVM(dB)", "PUSCH DMRS EVM(dB)" }, FrequencyMHz, PowerDbm, Evm[0], Evm[1]);
            
            UpgradeVerdict(Verdict.Pass);
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to read EVM: {ex.Message}");
        }
    }
}
