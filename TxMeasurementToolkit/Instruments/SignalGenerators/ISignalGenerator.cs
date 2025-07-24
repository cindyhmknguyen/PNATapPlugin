using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TxMeasurementToolkit.Instruments.SignalGenerators;

namespace TxMeasurementToolkit.Instruments.SignalGenerators
{
    public enum OutputPort
    {
        RfOut,
        Hd,
        Rfio1,
        Rfio2
    }


    public interface ISignalGenerator
    {
        void Initialize();
        //void SetAmplitudeCorrections(string amplitudeCorrectionsFilePath, int rfChannelNumber);
        //void SetFixtureCorrections(string fixtureCorrectionsFilePath, int rfChannelNumber);
        //void SetDutCorrections(string dutCorrectionsFilePath, int rfChannelNumber);
        void LoadARBMemory(string path, string name);
        void SetARB(bool arb);
        void SetOutputPort(int port);
        void SetFrequency(double frequency);
        void SetPower(double power);
        //void SetSourcePort(string portName);
        void EnableSourceCw();
        void DisableSourceCw();


        // NEW
        void ConfigureInternalLoopbackTrigger(bool enable, double triggerDelay);
        void ConfigureSourceRf(bool outputEnable, double frequency = 1e9, double power = 0.0, OutputPort port = OutputPort.RfOut);

    }
}
