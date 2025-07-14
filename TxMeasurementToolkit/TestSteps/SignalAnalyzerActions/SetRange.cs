using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Set Range", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the power range.")]
public class SetRange : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Power (dBm)")]
    public double PowerDbm { get; set; } = 0;

    [Display("Headroom (dBm)")]
    public double HeadroomDbm { get; set; } = 0;

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            double total = PowerDbm + HeadroomDbm;
            Log.Info($"Setting power range to {total} dBm...");
            SignalAnalyzer.SetRange(PowerDbm, HeadroomDbm);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Power range set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set power range: {ex.Message}");
        }
    }
}
