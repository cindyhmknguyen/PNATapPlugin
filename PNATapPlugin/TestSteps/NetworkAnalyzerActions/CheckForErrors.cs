using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Check For Errors", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Check for errors.")]
public class CheckForErrors : TestStep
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
            Log.Info("Checking for errors...");
            int errors = NetworkAnalyzer.CheckForErrors();
            UpgradeVerdict(Verdict.Pass);
            Log.Info($"Checking for number of errors successfully: {errors} errors.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to check for errors: {ex.Message}");
        }
    }
}
