using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM PUSCH Antenna Ports Configuration ID", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM PUSCH AntennaPortsConfigurationID.")]
public class SetEvmPuschAntennaPortsConfigId : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Antenna Ports Configuration ID")]
    public int ID { get; set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM PUSCH AntennaPortsConfigurationID to {ID}...");
            SignalAnalyzer.SetEvmPuschAntennaPortsConfigId(ID);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM PUSCH AntennaPortsConfigurationID set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM PUSCH AntennaPortsConfigurationID: {ex.Message}");
        }
    }
}