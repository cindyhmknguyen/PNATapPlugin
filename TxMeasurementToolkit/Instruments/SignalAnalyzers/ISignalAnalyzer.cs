using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using TxMeasurementToolkit.TestSteps.PowerSensorActions;
using TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;
using TxMeasurementToolkit.TestSteps.SignalGeneratorActions;

namespace TxMeasurementToolkit.Instruments.SignalAnalyzers
{
    public enum AnalyzerTypes
    {
        CHP,
        OBW,
        ACP,
        EVM,
        
    }

    public enum NRBandwidth
    {
        BW3,
        BW5,
        BW10,
        BW15,
        BW20,
        BW25,
        BW30,
        BW35,
        BW40,
        BW45,
        BW50,
        BW60,
        BW70,
        BW80,
        BW90,
        BW100,
        BW200,
        BW400,
        BW800,
        BW1600,
        BW2000
    }

    public enum FilterShape
    {
        GAUSsian,
        FLATtop,
        SNYQuist, 
        RSNYquist,
        RCOSine,
        RRCosine
    }

    public enum ReceiverAcquisitionTrigger
    {
        //None,
        //FrontPanelTrig1,
        //FrontPanelTrig2,
        //PxiBackplane0,
        //PxiBackplane1,
        //PxiBackplane2,
        //PxiBackplane3,
        //PxiBackplane4,
        //PxiBackplane5,
        //PxiBackplane6,
        //PxiBackplane7,
        //Internal,
        //RfBurst,
        //Video,
        //Software,

        EXTernal1,
        EXTernal2,
        EXTernal3,
        AEXTernal,
        IMMediate,
        LEVel,
        FMT,
        LINE,
        ADC,
        FRAMe,
        RFBurst,
        VIDeo,
        IQMag,
        IDEMod,
        QDEMod,
        IINPut,
        QINPut,
        AIQMag,
        PXI,
        INTernal,
        PRTChandet,
        PRTFrame,
        PRTEvent
    }


    public enum InputPort
    {
        RfIn,
        Hd,
        Rfio1,
        Rfio2
    }

    public class AcpResultParameters
    {
        public double ReferencePower;
        public bool Overload;
        public List<double> LowerAbsIntegratedPower;
        public List<double> LowerRelIntegratedPower;
        public List<double> UpperAbsIntegratedPower;
        public List<double> UpperRelIntegratedPower;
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


        // NEW
        void GetArbInformation(string testFileName, out double sampleRate, out double rmsPower);
        void CalculatePAPR(double rms, out double papr);
        //void SetBandwidth(NRBandwidth bw);
        
        //void ConfigurePowerServoFftAcquisition(double sampleRate, double duration, FilterShape filterShape, double filterBw, ReceiverAcquisitionTrigger triggerType);
        void SetPowerServoSampleRate(double sampleRate);
        void SetPowerServoDuration(double duration);
        void SetPowerServoFilterShape(FilterShape filterShape);
        void SetPowerServoFilterBw(double filterBw);
        void SetPowerServoTriggerType(ReceiverAcquisitionTrigger triggerType);

        void SetEvmSampleRate(double sampleRate);
        void SetEvmDuration(double duration);
        void SetEvmTriggerType(ReceiverAcquisitionTrigger triggerType);
        void SetEvmTriggerDelay(double triggerDelay);

        void ClearAllResults();
        void ConfigureReceiverRf(double frequency, double power, double PAPR = 0.0, InputPort port = InputPort.RfIn, bool inputTerminated = false, double mixerLevelOffset = 0.0);
        void ConfigurePowerServo(double targetPower, double paGain, double margin, double inputLoss, double outputLoss);
        void CreateTestId(double freq, double power, out string testId);
        void Start(string testId = "DefaultTestId");
        bool WaitForCompletion(int timeout = 2000);
        //List<string> GetAllTestIds();
        void ReadPowerServo(out double channelPower, out bool servoPass, out bool overload, out int servoCount, string testId = "DefaultTestId");
        void ReadAcp(out double[] acp, string testId = "DefaultTestId");
        void ReadEvm(out double[] evm, string testId = "DefaultTestId");

        void SetAcpOffsetFreq(double[] offsetFreq);
        void SetAcpIntegrateBw(double[] offsetFreq);
        void SetAcpAvgNumber(int avg);
        //void SetAcpRefChp(bool refChp); //XX??

        void SetEvmAnalysisBoundary(string aBoundary);
        void SetEvmMeasurementInterval(int interval);
        void SetEvmMeasurementOffset(int offset);
        void SetEvmResultLength(int len);
        void SetEvmSamplingBoundary(string sBoundary);
        void SetEvmSearchLength(double len);
        void SetEvmStartingSubframe(int sub);
        void SetEvmBw(string bw);
        void SetEvmCellIdentity(int id);
        void SetEvmFreqOffset(double offset);
        void SetEvmRbLength(int len);
        void SetEvmRbStart(int start);
        void SetEvmScs(string scs);
        void SetEvmPuschMcsIdx(int idx);
        void SetEvmPuschMcsTableName(string name);
        void SetEvmPuschTopModScheme(string scheme);
        void SetEvmPuschRbLength(string len);
        void SetEvmPuschRbStart(int start);
        void SetEvmPuschSlotRanges(string ranges);
        void SetEvmPuschSlotFormat(string format);
        void SetEvmPuschFirstSymbolIdx(int idx);
        void SetEvmPuschLastSymbolIdx(int idx);
        void SetEvmPuschRAScheme(string scheme);
        void SetEvmPuschRnti(int rnti);
        void SetEvmPuschTPrecodingEnabled(bool enable);
        void SetEvmPuschDmrsPowerBoosting(int boost);
        void SetEvmPuschDmrsTAPos(int pos);
        void SetEvmPuschDmrsAddPos(int pos);
        void SetEvmPuschDmrsMap(string map);
        void SetEvmPuschDmrsConfig(string config);
        void SetEvmPuschAntennaPortsConfigId(int id);
        void SetEvmDCSubcarrierIgnored(bool enable);
        void SetEvmSymbolPhaseCompensationSource(bool enable, double freq);
        void SetEvmAmpTrackingEnabled(bool enable);
        void SetEvmPhaseTrackingEnabled(bool enable);
        void SetEvmTrackingRef(string track);
        void SetEvmEqualizationRef(string eq);

        // ADDITIONS
        void SetDuplexMode(string eq);
        void SetFrameTrigger(bool enable = true);
        void SetAutoTimingAdjustment(bool enable = false);
        void SetTriggerHoldoff(double time = 0.004, bool enable = false, string type = "NORMal");

    }
}
