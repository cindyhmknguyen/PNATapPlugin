using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;

namespace TxMeasurementToolkit.Instruments.SignalAnalyzers
{
    public interface ISignalAnalyzer
    {
        void Initialize();
        string GetMode();
        void SetModeCHP();
        void SetModeEVM();
        void SetOutputPort(int port);
        void SetFrequency(double frequency);
        void SetPower(double power);
        void SetModulation(bool modulation);
        void SetUplink();
        void SetBandwidth(double bw);
        void ApplyPreset();
        void SetPUSCHAutoDetect(bool auto);
        double[] Measure();
    }
}
