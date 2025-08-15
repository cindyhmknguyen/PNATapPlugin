using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Wait For Completion", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Wait for completion.")]
public class WaitForCompletion : TestStep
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
            Log.Info("Waiting for completion...");
            NetworkAnalyzer.WaitForCompletion();
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Waited for completion successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to wait for completion: {ex.Message}");
        }
    }
}
