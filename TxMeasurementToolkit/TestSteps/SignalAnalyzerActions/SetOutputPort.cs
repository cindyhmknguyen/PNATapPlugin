using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Output Port", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the output port.")]
public class SetOutputPort : TestStep
{
    [Display("Signal Generator")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("RFIO Port")]
    public int Port { get; set; } = 2;

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting output port to RFIO{Port}...");
            SignalAnalyzer.SetOutputPort(Port);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Output port set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set output port: {ex.Message}");
        }
    }
}
