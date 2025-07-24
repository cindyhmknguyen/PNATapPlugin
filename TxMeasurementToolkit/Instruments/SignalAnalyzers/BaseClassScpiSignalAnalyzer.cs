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


        // NEW
        public abstract void GetArbInformation(string testFileName, out double sampleRate, out double rmsPower);
        public abstract void CalculatePAPR(double rms, out double papr);
        //public abstract void SetBandwidth(NRBandwidth bw); //Already above?

        //public abstract void ConfigurePowerServoFftAcquisition(double sampleRate, double duration, FilterShape filterShape, double filterBw, ReceiverAcquisitionTrigger triggerType);
        public abstract void SetPowerServoSampleRate(double sampleRate);
        public abstract void SetPowerServoDuration(double duration);
        public abstract void SetPowerServoFilterShape(FilterShape filterShape);
        public abstract void SetPowerServoFilterBw(double filterBw);
        public abstract void SetPowerServoTriggerType(ReceiverAcquisitionTrigger triggerType);

        //public abstract void SetEvmSampleRate(double sampleRate);
        //public abstract void SetEvmDuration(double duration);
        //public abstract void SetEvmTriggerType(ReceiverAcquisitionTrigger triggerType);
        //public abstract void SetEvmTriggerDelay(double triggerDelay);

        public abstract void ClearAllResults();
        public abstract void ConfigureReceiverRf(double frequency, double power, double PAPR = 0.0, InputPort port = InputPort.RfIn, bool inputTerminated = false, double mixerLevelOffset = 0.0);
        public abstract void ConfigurePowerServo(double targetPower, double paGain, double margin, double inputLoss, double outputLoss);
        public abstract void CreateTestId(double freq, double power, out string testId);
        public abstract void Start(string testId = "DefaultTestId");
        public abstract bool WaitForCompletion(int timeoutMs = 2000);
        //public abstract List<string> GetAllTestIds();
        public abstract void ReadPowerServo(out double channelPower, out bool servoPass, out bool overload, out int servoCount, string testId = "DefaultTestId");
        //public abstract void ReadAcp(ref AcpResultParameters acp, string testId = "DefaultTestId");
        //public abstract void ReadEvm(ref double[] evm, string testId = "DefaultTestId");


    }
}