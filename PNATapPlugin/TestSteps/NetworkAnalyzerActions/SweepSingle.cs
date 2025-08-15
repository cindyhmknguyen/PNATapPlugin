using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Take Single Sweep", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Take single sweep.")]
public class SweepSingle : TestStep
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
            Log.Info("Taking a Single sweep...");
            NetworkAnalyzer.SweepSingle();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Sweep taken successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to take single sweep: {ex.Message}");
        }
    }
}
