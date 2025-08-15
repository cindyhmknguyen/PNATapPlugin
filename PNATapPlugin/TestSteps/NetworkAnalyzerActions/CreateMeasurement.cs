using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Create Measurement", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Create the measurement.")]
public class CreateMeasurement : TestStep
{
    [Display("Network Analyzer")]
    public BaseClassScpiNetworkAnalyzer NetworkAnalyzer { get; set; }

    [Display("Measurement Type")]
    public string MeasType { get; set; } = "S11";


    public override void Run()
    {
        if (NetworkAnalyzer == null)
        {
            Log.Error("No network analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Creating measurement...");
            NetworkAnalyzer.CreateMeasurement(MeasType);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Measurement created successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to create measurement: {ex.Message}");
        }
    }
}
