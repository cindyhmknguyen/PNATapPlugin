using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Get ARB Information", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Retrieves ARB sample rate and RMS power from a test file.")]
public class GetArbInformation : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Test File Name")]
    public string TestFileName { get; set; }

    [Display("Sample Rate")]
    [Output]
    public double SampleRate { get; private set; }

    [Display("RMS Power")]
    [Output]
    public double RmsPower { get; private set; }


    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Getting ARB information for file: {TestFileName}...");
            SignalAnalyzer.GetArbInformation(TestFileName, out double sampleRate, out double rmsPower);
            SampleRate = sampleRate;
            RmsPower = rmsPower;
            Log.Info($"Sample Rate: {SampleRate} Hz, RMS Power: {RmsPower} dBm");
            UpgradeVerdict(Verdict.Pass);
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to get ARB information: {ex.Message}");
        }
    }
}
