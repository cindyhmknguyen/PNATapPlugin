using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using TxMeasurementToolkit.Instruments.SignalGenerators;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Generator --> Set Output Port", Group: "TxMeasurementToolkit/TestSteps/SignalGeneratorActions", Description: "Sets the output port.")]
public class SetOutputPort : TestStep
{
    [Display("Signal Generator")]
    public BaseClassScpiSignalGenerator SignalGenerator { get; set; }

    [Display("RFIO Port")]
    public int Port { get; set; } = 2;

    public override void Run()
    {
        if (SignalGenerator == null)
        {
            Log.Error("No signal generator selected.");
            return;
        }

        try
        {
            Log.Info($"Setting output port to RFIO{Port}...");
            SignalGenerator.SetOutputPort(Port);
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
