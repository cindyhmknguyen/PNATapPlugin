using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Input Port", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the input port.")]
public class SetInputPort : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("RFIO Port")]
    public int Port { get; set; } = 1;

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting input port to RFIO{Port}...");
            SignalAnalyzer.SetInputPort(Port);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Input port set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set input port: {ex.Message}");
        }
    }
}
