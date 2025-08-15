using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Display Measurement", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Display the measurement.")]
public class DisplayMeasurement : TestStep
{
    [Display("Network Analyzer")]
    public BaseClassScpiNetworkAnalyzer NetworkAnalyzer { get; set; }

    [Display("Window number")]
    public int Window { get; set; } = 1;


    public override void Run()
    {
        if (NetworkAnalyzer == null)
        {
            Log.Error("No network analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Displaying measurement...");
            NetworkAnalyzer.DisplayMeasurement(Window);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Measurement displayed successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to display the measurement: {ex.Message}");
        }
    }
}
