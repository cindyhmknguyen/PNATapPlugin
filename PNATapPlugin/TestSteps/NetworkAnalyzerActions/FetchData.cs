using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using System;

namespace PNATapPlugin.TestSteps.NetworkAnalyzerActions;

[Display("Network Analyzer --> Fetch Data", Group: "PNATapPlugin/TestSteps/NetworkAnalyzerActions", Description: "Fetch data.")]
public class FetchData : TestStep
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
            Log.Info("Fetching measurement results...");
            float[] traceData = NetworkAnalyzer.FetchData();
            Log.Info($"Trace data: {string.Join(", ", traceData)}");
            UpgradeVerdict(Verdict.Pass);
            Log.Info("Measurement results fetched successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to fetch measurement results: {ex.Message}");
        }
    }
}
