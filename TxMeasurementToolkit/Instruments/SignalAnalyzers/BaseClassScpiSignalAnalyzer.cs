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

        public abstract void SetEvmSampleRate(double sampleRate);
        public abstract void SetEvmDuration(double duration);
        public abstract void SetEvmTriggerType(ReceiverAcquisitionTrigger triggerType);
        public abstract void SetEvmTriggerDelay(double triggerDelay);

        public abstract void ClearAllResults();
        public abstract void ConfigureReceiverRf(double frequency, double power, double PAPR = 0.0, InputPort port = InputPort.RfIn, bool inputTerminated = false, double mixerLevelOffset = 0.0);
        public abstract void ConfigurePowerServo(double targetPower, double paGain, double margin, double inputLoss, double outputLoss);
        public abstract void CreateTestId(double freq, double power, out string testId);
        public abstract void Start(string testId = "DefaultTestId");
        public abstract bool WaitForCompletion(int timeout = 2000);
        //public abstract List<string> GetAllTestIds();
        public abstract void ReadPowerServo(out double channelPower, out bool servoPass, out bool overload, out int servoCount, string testId = "DefaultTestId");
        public abstract void ReadAcp(out double[] acp, string testId = "DefaultTestId");
        public abstract void ReadEvm(out double[] evm, string testId = "DefaultTestId");

        public abstract void SetAcpOffsetFreq(double[] offsetFreq);
        public abstract void SetAcpIntegrateBw(double[] offsetFreq);
        public abstract void SetAcpAvgNumber(int avg);
        //public abstract void SetAcpRefChp(bool refChp); //XX??

        public abstract void SetEvmAnalysisBoundary(string aBoundary);
        public abstract void SetEvmMeasurementInterval(int interval);
        public abstract void SetEvmMeasurementOffset(int offset);
        public abstract void SetEvmResultLength(int len);
        public abstract void SetEvmSamplingBoundary(string sBoundary);
        public abstract void SetEvmSearchLength(double len);
        public abstract void SetEvmStartingSubframe(int sub);
        public abstract void SetEvmBw(string bw);
        public abstract void SetEvmCellIdentity(int id);
        public abstract void SetEvmFreqOffset(double offset);
        public abstract void SetEvmRbLength(int len);
        public abstract void SetEvmRbStart(int start);
        public abstract void SetEvmScs(string scs);
        public abstract void SetEvmPuschMcsIdx(int idx);
        public abstract void SetEvmPuschMcsTableName(string name);
        public abstract void SetEvmPuschTopModScheme(string scheme);
        public abstract void SetEvmPuschRbLength(string len);
        public abstract void SetEvmPuschRbStart(int start);
        public abstract void SetEvmPuschSlotRanges(string ranges);
        public abstract void SetEvmPuschSlotFormat(string format);
        public abstract void SetEvmPuschFirstSymbolIdx(int idx);
        public abstract void SetEvmPuschLastSymbolIdx(int idx);
        public abstract void SetEvmPuschRAScheme(string scheme);
        public abstract void SetEvmPuschRnti(int rnti);
        public abstract void SetEvmPuschTPrecodingEnabled(bool enable);
        public abstract void SetEvmPuschDmrsPowerBoosting(int boost);
        public abstract void SetEvmPuschDmrsTAPos(int pos);
        public abstract void SetEvmPuschDmrsAddPos(int pos);
        public abstract void SetEvmPuschDmrsMap(string map);
        public abstract void SetEvmPuschDmrsConfig(string config);
        public abstract void SetEvmPuschAntennaPortsConfigId(int id);
        public abstract void SetEvmDCSubcarrierIgnored(bool enable);
        public abstract void SetEvmSymbolPhaseCompensationSource(bool enable, double freq);
        public abstract void SetEvmAmpTrackingEnabled(bool enable);
        public abstract void SetEvmPhaseTrackingEnabled(bool enable);
        public abstract void SetEvmTrackingRef(string track);
        public abstract void SetEvmEqualizationRef(string eq);

        // ADDITIONS
        public abstract void SetDuplexMode(string eq);
        public abstract void SetFrameTrigger(bool enable = true);
        public abstract void SetAutoTimingAdjustment(bool enable = false);
        public abstract void SetTriggerHoldoff(double time = 0.004, bool enable = false, string type = "NORMal");

        //public abstract void Edits();

    }
}