using TxMeasurementToolkit.Instruments.SignalGenerators;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalGeneratorActions;

[Display("Signal Generator --> Configure Source Rf", Group: "TxMeasurementToolkit/TestSteps/SignalGeneratorActions", Description: "Configure Source Rf.")]
public class ConfigureSourceRf : TestStep
{
    [Display("Signal Generator")]
    public BaseClassScpiSignalGenerator SignalGenerator { get; set; }

    [Display("Output Enable")]
    public bool OutputEnable { get; set; }

    [Display("Frequency (Hz)")]
    public double Freq { get; set; } = 1e9;

    [Display("Power (dBm)")]
    public double Power { get; set; } = 0.0;

    [Display("Port")]
    public Instruments.SignalGenerators.OutputPort Port { get; set; } = Instruments.SignalGenerators.OutputPort.RfOut;


    public override void Run()
    {
        if (SignalGenerator == null)
        {
            Log.Error("No signal generator selected.");
            return;
        }

        try
        {
            Log.Info($"Configuring Source Rf...");
            SignalGenerator.ConfigureSourceRf(OutputEnable, Freq, Power, Port);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Configured Source Rf successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to Configure Source Rf: {ex.Message}");
        }
    }
}
