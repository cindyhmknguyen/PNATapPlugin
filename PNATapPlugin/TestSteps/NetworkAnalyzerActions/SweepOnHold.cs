using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Sweep On Hold", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Put Sweep in Hold mode.")]
public class SweepOnHold : TestStep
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
            Log.Info("Putting Sweep in Hold mode...");
            NetworkAnalyzer.SweepOnHold();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Sweep put in Hold mode successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to put Sweep in Hold mode: {ex.Message}");
        }
    }
}
