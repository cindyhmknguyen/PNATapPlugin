using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;
using System.Collections.Generic;

namespace TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;

[Display("Signal Analyzer --> Configure PUSCH", Group: "TxMeasurementToolkit/TestSteps/SignalAnalyzerActions", Description: "Parent step for PUSCH configs.")]
[AllowAnyChild]
public class ConfigurePusch : TestStep
{
    [Display("Signal Analyzer")]
    public BaseClassScpiSignalAnalyzer SignalAnalyzer { get; set; }


    public ConfigurePusch()
    {
        this.ChildTestSteps.Add(new SetEvmPuschTopModScheme());
        this.ChildTestSteps.Add(new SetEvmPuschRbLength());
        this.ChildTestSteps.Add(new SetEvmPuschRbStart());
        this.ChildTestSteps.Add(new SetEvmPuschSlotRanges());
        this.ChildTestSteps.Add(new SetEvmPuschSlotFormat());
        this.ChildTestSteps.Add(new SetEvmPuschFirstSymbolIdx());
        this.ChildTestSteps.Add(new SetEvmPuschLastSymbolIdx());
        this.ChildTestSteps.Add(new SetEvmPuschRAScheme());
        this.ChildTestSteps.Add(new SetEvmPuschRnti());
        this.ChildTestSteps.Add(new SetEvmPuschTPrecodingEnabled());
        this.ChildTestSteps.Add(new SetEvmPuschDmrsPowerBoosting());
        this.ChildTestSteps.Add(new SetEvmPuschDmrsTAPos());
        this.ChildTestSteps.Add(new SetEvmPuschDmrsAddPos());
        this.ChildTestSteps.Add(new SetEvmPuschDmrsMap());
        this.ChildTestSteps.Add(new SetEvmPuschDmrsConfig());
        this.ChildTestSteps.Add(new SetEvmPuschAntennaPortsConfigId());
        this.ChildTestSteps.Add(new SetEvmPuschMcsIdx());
        this.ChildTestSteps.Add(new SetEvmPuschMcsTableName());

        Common.SetParameterOnChildren(["ModScheme"], "QAM256", ChildTestSteps);
        Common.SetParameterOnChildren(["RbLen"], "RB16", ChildTestSteps);
        Common.SetParameterOnChildren(["Start"], 0, ChildTestSteps);
        Common.SetParameterOnChildren(["Ranges"], "0,20", ChildTestSteps);
        Common.SetParameterOnChildren(["Format"], "SF1", ChildTestSteps);
        Common.SetParameterOnChildren(["FirstIdx"], 0, ChildTestSteps);
        Common.SetParameterOnChildren(["LastIdx"], 13, ChildTestSteps);
        Common.SetParameterOnChildren(["RAScheme"], "TYPE1", ChildTestSteps);
        Common.SetParameterOnChildren(["Rnti"], 1, ChildTestSteps);
        Common.SetParameterOnChildren(["TPrecodingEnable"], false, ChildTestSteps);
        Common.SetParameterOnChildren(["Boost"], 0, ChildTestSteps);
        Common.SetParameterOnChildren(["TAPos"], 2, ChildTestSteps);
        Common.SetParameterOnChildren(["AddPos"], 0, ChildTestSteps);
        Common.SetParameterOnChildren(["Map"], "TYPEA", ChildTestSteps);
        Common.SetParameterOnChildren(["Config"], "TYPE1", ChildTestSteps);
        Common.SetParameterOnChildren(["ID"], 0, ChildTestSteps);
        Common.SetParameterOnChildren(["McsIdx"], 20, ChildTestSteps);
        Common.SetParameterOnChildren(["TableName"], "TABLe2", ChildTestSteps);

    }

    public override void Run()
    {
        if (SignalAnalyzer == null)
        {
            Log.Error("No signal analyzer selected.");
            return;
        }

        try
        {
            Log.Info("Configuring PUSCH...");
            
            RunChildSteps();
            //foreach (var child in this.ChildTestSteps)
            //{
            //    RunChildStep(child);
            //}

            UpgradeVerdict(Verdict.Pass);
            Log.Info("PUSCH configured successfully.");
        }
        catch (Exception ex)
        {
            UpgradeVerdict(Verdict.Error);
            Log.Error($"Failed to configure PUSCH: {ex.Message}");
        }
    }
}
