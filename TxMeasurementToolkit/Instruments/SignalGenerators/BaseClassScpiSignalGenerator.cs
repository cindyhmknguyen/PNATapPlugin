using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TxMeasurementToolkit.Instruments.SignalGenerators;
using OpenTap;
using OpenTap.Metrics;
using OpenTap.Metrics.AssetDiscovery;

namespace TxMeasurementToolkit.Instruments.SignalGenerators
{
    public abstract class BaseClassScpiSignalGenerator : ScpiInstrument, ISignalGenerator
    {
        protected BaseClassScpiSignalGenerator()
        {
            // No need to pass a visaAddress variable explicitly to this class constructor.
            // BaseClassScpiSignalGenerator inherits from the OpenTap ScpiInstrument class, which automatically exposes
            // a user input field for VISA Address in the KS8400 GUI.
        }
        
        public abstract void Initialize();
        //public abstract void SetAmplitudeCorrections(string amplitudeCorrectionsFilePath, int rfChannelNumber);
        //public abstract void SetFixtureCorrections(string fixtureCorrectionsFilePath, int rfChannelNumber);
        //public abstract void SetDutCorrections(string dutCorrectionsFilePath, int rfChannelNumber);
        public abstract void LoadARBMemory(string path, string name);
        public abstract void SetARB(bool arb);
        public abstract void SetOutputPort(int port);
        public abstract void SetFrequency(double frequency);
        public abstract void SetPower(double power);
        //public abstract void SetSourcePort(string portName);
        //public abstract void ClearFlatness();
        public abstract void EnableSourceCw();
        public abstract void DisableSourceCw();


        // NEW
        public abstract void ConfigureInternalLoopbackTrigger(bool enable, double triggerDelay); //??
        public abstract void ConfigureSourceRf(bool outputEnable, double frequency = 1e9, double power = 0.0, OutputPort port = OutputPort.RfOut);

    }
}

