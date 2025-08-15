using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Set Sweep Points", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Set the number of sweep points.")]
public class SetSweepPoints : TestStep
{
    [Display("Network Analyzer")]
    public BaseClassScpiNetworkAnalyzer NetworkAnalyzer { get; set; }

    [Display("Number of points")]
    public int Points { get; set; } = 51;


    public override void Run()
    {
        if (NetworkAnalyzer == null)
        {
            Log.Error("No network analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Setting number of sweep points...");
            NetworkAnalyzer.SetSweepPoints(Points);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Number of sweep points set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set the number of sweep points: {ex.Message}");
        }
    }
}
