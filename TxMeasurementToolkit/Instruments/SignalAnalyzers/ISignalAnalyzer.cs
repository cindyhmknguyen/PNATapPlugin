using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

namespace TxMeasurementToolkit.Instruments.SignalAnalyzers
{
    public enum AnalyzerTypes
    {
        CHP,
        OBW,
        ACP,
        EVM,
        
    }
    
    public interface ISignalAnalyzer
    {
        void Initialize();
        MeasureModes GetMode();
        void SetMode(MeasureModes mode);
        void SetInputPort(int port);
        void SetFrequency(double frequency);
        void SetRange(double power, double headroom);
        void OptimizeRange();
        void SetModulation(bool modulation);
        void SetUplink();
        void SetBandwidth(double bw);
        void ApplyPreset();
        void SetPUSCHAutoDetect(bool auto);
        void SetAcquisition(bool continuous);
        void SetAveraging(bool averaging, int count);
        Results Measure();
    }
}
