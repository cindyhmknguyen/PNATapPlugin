using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Set Start Frequency", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Set start frequency.")]
public class SetStartFreq : TestStep
{
    [Display("Network Analyzer")]
    public BaseClassScpiNetworkAnalyzer NetworkAnalyzer { get; set; }

    [Display("Start frequency (Hz)")]
    public double Start { get; set; } = 1e9;


    public override void Run()
    {
        if (NetworkAnalyzer == null)
        {
            Log.Error("No network analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Setting start frequency...");
            NetworkAnalyzer.SetStartFreq(Start);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Start frequency set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set start frequency: {ex.Message}");
        }
    }
}
