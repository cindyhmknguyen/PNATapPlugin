using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Add Window", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Add a new window.")]
public class AddWindow : TestStep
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
            Log.Info("Adding a window...");
            NetworkAnalyzer.AddWindow();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Window added successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to add a window: {ex.Message}");
        }
    }
}
