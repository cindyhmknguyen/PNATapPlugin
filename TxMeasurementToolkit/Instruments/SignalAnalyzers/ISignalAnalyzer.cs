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
        void SetMode(string mode);
        void SetInputPort(int port);
        void SetFrequency(double frequency);
        void SetPower(double power);
        void SetModulation(bool modulation);
        void SetUplink();
        void SetBandwidth(double bw);
        void ApplyPreset();
        void SetPUSCHAutoDetect(bool auto);
        void SetAcquisition(bool continuous);
        void SetAveraging(bool averaging, int count);
        double[] Measure();
    }
}
