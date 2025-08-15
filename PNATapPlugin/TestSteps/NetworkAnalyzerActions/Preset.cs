using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Preset", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Preset the instrument.")]
public class Preset : TestStep
{
    [Display("Network Analyzer")]
    public BaseClassScpiNetworkAnalyzer NetworkAnalyzer { get; set; }

    public override void Run()
    {
        if (NetworkAnalyzer == null)
        {
            Log.Error("No network analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Presetting the instrument...");
            NetworkAnalyzer.Preset();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Instrument preset successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to preset the instrument: {ex.Message}");
        }
    }
}
