using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Read Power Servo", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Reads power servo results.")]
public class ReadPowerServo : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Test ID")]
    public string TestId { get; set; } = "DefaultTestId";

    [Display("Channel Power (dBm)")]
    [Output]
    public double ChannelPower { get; private set; }

    [Display("Servo Pass")]
    [Output]
    public bool ServoPass { get; private set; }

    [Display("Overload")]
    [Output]
    public bool Overload { get; private set; }

    [Display("Servo Count")]
    [Output]
    public int ServoCount { get; private set; }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Reading power servo results for Test ID: {TestId}...");
            SignalAnalyzer.ReadPowerServo(out double channelPower, out bool servoPass, out bool overload, out int servoCount, TestId);
            ChannelPower = channelPower;
            ServoPass = servoPass;
            Overload = overload;
            ServoCount = servoCount;

            Log.Info($"Channel Power: {ChannelPower} dBm, Servo Pass: {ServoPass}, Overload: {Overload}, Servo Count: {ServoCount}");
            UpgradeVerdict(Verdict.Pass);
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to read power servo: {ex.Message}");
        }
    }
}
