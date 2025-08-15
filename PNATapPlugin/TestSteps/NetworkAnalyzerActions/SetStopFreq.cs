using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Set Stop Frequency", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Set stop frequency.")]
public class SetStopFreq : TestStep
{
    [Display("Network Analyzer")]
    public BaseClassScpiNetworkAnalyzer NetworkAnalyzer { get; set; }

    [Display("Stop frequency (Hz)")]
    public double Stop { get; set; } = 2e9;


    public override void Run()
    {
        if (NetworkAnalyzer == null)
        {
            Log.Error("No network analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Setting stop frequency...");
            NetworkAnalyzer.SetStopFreq(Stop);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Stop frequency set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set stop frequency: {ex.Message}");
        }
    }
}
