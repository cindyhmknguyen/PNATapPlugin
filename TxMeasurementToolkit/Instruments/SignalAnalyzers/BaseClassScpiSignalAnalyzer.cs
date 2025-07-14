using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using OpenTap.Metrics.AssetDiscovery;

namespace TxMeasurementToolkit.Instruments.SignalAnalyzers
{
    public abstract class BaseClassScpiSignalAnalyzer : ScpiInstrument, ISignalAnalyzer
    {
        protected BaseClassScpiSignalAnalyzer()
        {
            // No need to pass a visaAddress variable explicitly to this class constructor.
            // BaseClassScpiSignalGenerator inherits from the OpenTap ScpiInstrument class, which automatically exposes
            // a user input field for VISA Address in the KS8400 GUI.
        }

        
        public abstract void Initialize();
        public abstract MeasureModes GetMode();
        public abstract void SetMode(MeasureModes mode);
        public abstract void SetInputPort(int port);
        public abstract void SetFrequency(double frequency);
        public abstract void SetRange(double power, double headroom);
        public abstract void OptimizeRange();
        public abstract void SetModulation(bool modulation);
        public abstract void SetUplink();
        public abstract void SetBandwidth(double bw);
        public abstract void ApplyPreset();
        public abstract void SetPUSCHAutoDetect(bool auto);
        public abstract void SetAcquisition(bool continuous);
        public abstract void SetAveraging(bool averaging, int count);
        public abstract Results Measure();
    }
}