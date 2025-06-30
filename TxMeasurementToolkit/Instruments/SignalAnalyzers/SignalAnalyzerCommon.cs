using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;


namespace TxMeasurementToolkit.Instruments.SignalAnalyzers
{
    // Common measurement modes for signal analyzers.
    public enum MeasureModes
    {
        CHP,
        OBW,
        SEM,
        ACP,
        EVM,
        MON
    }

    // CHP measurement results container.
    public struct CHPResults
    {
        public double CHP;
        public double PSD;
        public double[] Trace;

        //public CHPResults(double chp, double psd, double[] trace)
        //{
        //    ChannelPower = chp;
        //    PSD = psd;
        //    Trace = trace;
        //}
    }

    // EVM measurement results container.
    public struct EVMResults
    {
        public double PUSCH;
        public double DMRS;

        //public EVMResults(double pusch, double dmrs)
        //{
        //    PUSCH = pusch;
        //    DMRS = dmrs;
        //}
    }

    public struct Results
    {
        public List<string> Columns;
        public CHPResults CHPResult;
        public EVMResults EVMResult;
    }

}

