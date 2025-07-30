using OpenTap;
using System;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

[Display("Signal Analyzer --> Set EVM Symbol Phase Compensation Source", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Sets the EVM SymbolPhaseCompensationSource.")]
public class SetEvmSymbolPhaseCompensationSource : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }

    [Display("Auto Enable")]
    public bool Enable { get; set; }

    [Display("Phase Compensation Frequency (Hz)")]
    public double Freq { get; set; }


    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info($"Setting EVM SymbolPhaseCompensationSource to {Enable}...");
            SignalAnalyzer.SetEvmSymbolPhaseCompensationSource(Enable, Freq);
            UpgradeVerdict(Verdict.Pass);
            Log.Info("EVM SymbolPhaseCompensationSource set successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to set EVM SymbolPhaseCompensationSource: {ex.Message}");
        }
    }
}