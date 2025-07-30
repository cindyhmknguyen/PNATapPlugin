using OpenTap;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using TxMeasurementToolkit.TestSteps.SignalAnalyzerActions;
using static System.Net.Mime.MediaTypeNames;

namespace TxMeasurementToolkit.Instruments.SignalAnalyzers
{
    [Display("VXT3 Signal Analyzer", Group: "TXMeasurementToolkit/Instruments/SignalAnalyzers", Description: "Keysight VXT3 Signal Analyzer")]
    public class VXT3ScpiSignalAnalyzer : BaseClassScpiSignalAnalyzer
    {
        private MeasureModes _measMode = MeasureModes.CHP;
        public Results Result;

        public VXT3ScpiSignalAnalyzer()
        {
            // Additional initialization for the class constructor, if needed.
            Result = new Results();
            Result.Columns = new List<string>();
            Result.CHPResult = new CHPResults();
            Result.EVMResult = new EVMResults();
            Log.Info("Successfully instantiated VXT3ScpiSignalAnalyzer class.");
        }


        public override void Initialize()
        {
            Log.Info("Starting initialization of VXT3 Signal Analyzer...");

            // CHP setup
            //ScpiCommand(":INST:CONF:NR5G:CHP");

            ScpiCommand(":SYSTem:PRESet");
            //ScpiCommand(":OUTPut ON");
            //ScpiCommand(":OUTPut:MODulation:STATe OFF");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info($"Mode: {_measMode}");
            _measMode = (MeasureModes)Enum.Parse(typeof(MeasureModes), ScpiQuery<string>(":CONF?"));
            Log.Info($"Mode: {_measMode}");
            Log.Info("Initialization of VXT3 Signal Analyzer completed successfully.");
        }

        public override MeasureModes GetMode()
        {
            Log.Info("Getting measurement mode...");
            //string mode = ScpiQuery<string>(":CONF?");
            Log.Info($"Mode: {_measMode}");
            Log.Info("Measurement mode obtained successfully.");
            return _measMode;
        }

        public override void SetMode(MeasureModes mode)
        {
            Log.Info($"Setting measurement mode to {mode}...");
            ScpiCommand($":INST:CONF:NR5G:{mode}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            _measMode = mode;
            Log.Info($"Measurement mode set to {mode} successfully.");
        }

        public override void SetInputPort(int port)
        {
            Log.Info($"Setting input port to RFIO{port}...");
            ScpiCommand($":SENSe:FEED:RF:PORT:INPut RFIO{port}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Input port set successfully.");
        }

        public override void SetFrequency(double frequencyMHz)
        {
            Log.Info($"Setting output frequency to {frequencyMHz} MHz...");
            //ScpiCommand($":SENSe:FREQuency:CENTer {frequencyMHz} MHz");
            ScpiCommand($":SENSe:CCARrier:REFerence {frequencyMHz} MHz");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Output frequency set successfully.");
        }

        public override void SetRange(double powerDbm, double headroom)
        {
            double total = powerDbm + headroom;
            Log.Info($"Setting power range to {total} dBm...");
            ScpiCommand($":SENSe:POWer:RF:RANGe {total} dBm");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Power range set successfully.");
        }

        public override void OptimizeRange()
        {
            Log.Info($"Optimizing power range...");
            ScpiCommand($":SENSe:POWer:RF:RANGe:OPTimize IMMediate");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Power range optimized successfully.");
        }

        public override void SetModulation(bool modulation)
        {
            if (modulation)
            {
                Log.Info($"Turning ON the output modulation...");
                ScpiCommand($":OUTPut:MODulation:STATe ON");
            }
            else
            {
                Log.Info($"Turning OFF the output modulation...");
                ScpiCommand($":OUTPut:MODulation:STATe OFF");
            }
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Output modulation set successfully.");
        }

        public override void SetUplink()
        {
            Log.Info("Setting direction to Uplink...");
            ScpiCommand($":SENSe:RADio:STANdard:DIRection ULINk");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Direction set to Uplink successfully.");
        }

        public override void SetBandwidth(double bw)
        {
            Log.Info($"Setting bandwidth to {bw} MHz...");
            ScpiCommand($":SENSe:RADio:STANdard:PRESet:CARRier:BANDwidth B{bw}M");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Bandwidth set successfully.");
        }

        public override void ApplyPreset()
        {
            Log.Info("Applying preset...");
            ScpiCommand($":SENSe:RADio:STANdard:PRESet:IMMediate");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Preset applied successfully.");
        }

        public override void SetPUSCHAutoDetect(bool auto)
        {
            if (auto)
            {
                Log.Info($"Turning ON the PUSCH Auto Detect...");
                ScpiCommand($":SENSe:EVM:CCARrier0:PROFile:PUSCh:AUTO:DETect ON");
            }
            else
            {
                Log.Info($"Turning OFF the PUSCH Auto Detect...");
                ScpiCommand($":SENSe:EVM:CCARrier0:PROFile:PUSCh:AUTO:DETect OFF");
            }
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("PUSCH Auto Detect set successfully.");
        }

        public override void SetAcquisition(bool continuous)
        {
            if (continuous)
            {
                Log.Info($"Setting acquisition mode to Continuous...");
                ScpiCommand($":INITiate:CONTinuous ON");
            }
            else
            {
                Log.Info($"Setting acquisition mode to Single...");
                ScpiCommand($":INITiate:CONTinuous OFF");
            }
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Acquisition mode set successfully.");
        }

        public override void SetAveraging(bool averaging, int count)
        {
            if (averaging)
            {
                Log.Info($"Turning Averaging ON...");
                ScpiCommand($":SENSe:CHPower:AVERage:STATe ON");
                Log.Info("Averaging turned ON successfully.");
            }
            else
            {
                Log.Info($"Turning Averaging OFF...");
                ScpiCommand($":SENSe:CHPower:AVERage:STATe OFF");
                Log.Info("Averaging turned OFF successfully.");
            }
            
            Log.Info($"Setting Average count to {count}...");
            ScpiCommand($":SENSe:CHPower:AVERage:COUNt {count}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info($"Average count set to {count} successfully.");
        }

        public override Results Measure()
        {
            Log.Info($"Measuring {_measMode}...");

            ScpiCommand($":INIT:IMMediate"); // Software-triggering a capture

            //ScpiQuery($":FETCh:CHPower1?");
            switch (_measMode)
            {
                case MeasureModes.CHP:
                    {
                        double[] chp1 = ScpiQuery<double[]>($":FETCh:{_measMode}1?");
                        double[] chp2 = ScpiQuery<double[]>($":FETCh:{_measMode}2?");
                        //Result.Columns = ["Input Frequency(Mhz)", "Input Power(dBm)", "Channel Power(dBm/100MHz)", "PSD(dBm/Hz)", "Trace(dBm/resBW)"];
                        //Result.Columns = ["Input Frequency(Mhz)", "Input Power(dBm)", "Channel Power(dBm/100MHz)", "PSD(dBm/Hz)"];
                        Result.Columns = new List<string> { "Input Frequency(Mhz)", "Input Power(dBm)", "Channel Power(dBm/100MHz)", "PSD(dBm/Hz)" };
                        Result.CHPResult.CHP = chp1[0];
                        Result.CHPResult.PSD = chp1[1];
                        Result.CHPResult.Trace = chp2;
                        //ScpiQuery($":MEASure:CHPower1?");
                        //ScpiQuery($":READ:CHP1?");
                        break;
                    }
                case MeasureModes.EVM:
                    {
                        ScpiCommand($":SENSe:EVM:CCARrier0:REPort:DB ON");
                        double[] evm = ScpiQuery<double[]>($":FETCh:{_measMode}1102?");
                        //Result.Columns = ["Input Frequency(Mhz)", "Input Power(dBm)", "PUSCH EVM(%)", "PUSCH DMRS EVM(%)"];
                        Result.Columns = new List<string> { "Input Frequency(Mhz)", "Input Power(dBm)", "PUSCH EVM(dB)", "PUSCH DMRS EVM(dB)" };
                        Result.EVMResult.PUSCH = evm[0];
                        Result.EVMResult.DMRS = evm[3];
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            ScpiQuery("*OPC?"); // Wait for all operations to complete
            //Log.Info($"Channel power measured successfully.");
            Log.Info($"{_measMode} measured successfully.");
            return Result;
        }


        // NEW
        public override void GetArbInformation(string testFileName, out double sampleRate, out double rmsPower)
        {
            Log.Info($"Getting Arb Information...");
            
            ScpiCommand($":SOURce:RADio:ARB:WAVeform {testFileName}");
            sampleRate = ScpiQuery<double>(":SOURce:RADio:ARB:SCLock:RATE?");
            rmsPower = ScpiQuery<double>(":SOURce:RADio:ARB:RMS?");

            ScpiQuery("*OPC?"); // Wait for all operations to completeF
            Log.Info("Got Arb Information successfully.");
        }

        public override void CalculatePAPR(double rms, out double papr)
        {
            Log.Info("Calculating PAPR...");
            papr = -20 * Math.Log10(rms);
            Log.Info("PAPR calculated successfully.");
        }


        public override void SetPowerServoSampleRate(double sampleRate)
        {
            Log.Info($"Setting Power Servo Sample Rate to {sampleRate} MHz...");
            ScpiCommand($":SENSe:WAVeform:SRATe {sampleRate} MHz");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Power Servo Sample Rate set successfully.");
        }

        public override void SetPowerServoDuration(double duration)  //??
        {
            Log.Info($"Setting Power Servo Duration to {duration} seconds...");
            ScpiCommand($"___");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Power Servo Duration set successfully.");
        }

        public override void SetPowerServoFilterShape(FilterShape filterShape)
        {
            Log.Info($"Setting Power Servo Filter Shape...");
            ScpiCommand($":SENSe:WAVeform:DIF:FILTer:TYPE {filterShape}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Power Servo Filter Shape set successfully.");
        }

        public override void SetPowerServoFilterBw(double filterBw)
        {
            Log.Info($"Setting Power Servo Filter Bandwidth...");
            ScpiCommand($":SENSe:WAVeform:DIF:FILTer:BANDwidth {filterBw}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Power Servo Filter Bandwidth set successfully.");
        }

        public override void SetPowerServoTriggerType(ReceiverAcquisitionTrigger triggerType)
        {
            Log.Info($"Setting Power Servo Trigger Type...");
            ScpiCommand($":TRIGger:{_measMode}:SEQuence:SOURce {triggerType}");            
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Power Servo Trigger Type set successfully.");
        }


        public override void SetEvmSampleRate(double sampleRate)
        {
            Log.Info($"Setting Evm Sample Rate...");
            ScpiCommand($":SENSe:WAVeform:SRATe {sampleRate} MHz");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Set Evm Sample Rate successfully.");            
        }

        public override void SetEvmDuration(double duration) //??
        {
            Log.Info($"Setting Evm Sample Rate...");
            ScpiCommand($"___");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Set Evm Sample Rate successfully.");
        }

        public override void SetEvmTriggerType(ReceiverAcquisitionTrigger triggerType)
        {
            Log.Info($"Setting Evm Trigger Type...");
            ScpiCommand($":TRIGger:{_measMode}:SEQuence:SOURce {triggerType}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Evm Trigger Type set successfully.");
        }

        public override void SetEvmTriggerDelay(double triggerDelay)
        {
            Log.Info($"Setting Evm Trigger Delay...");
            ScpiCommand($":TRIGger:SEQuence:INTernal:DELay {triggerDelay}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Set Evm Trigger Delay successfully.");
        }


        public override void ClearAllResults()
        {
            Log.Info($"Clearing All Results...");
            ScpiCommand("*CLS");
            Log.Info("Cleared All Results successfully.");
        }

        public override void ConfigureReceiverRf(double frequency, double power, double PAPR = 0.0, InputPort port = InputPort.RfIn, bool inputTerminated = false, double mixerLevelOffset = 0.0)
        {
            Log.Info("Configuring Receiver Rf...");

            SetFrequency(frequency);
            OptimizeRange();
            //SetRange(power, 15); // Makes this step faster but "Read" step slower
            ScpiCommand($":SENSe:POWer:RF:RANGe:PARatio {PAPR}");            
            //SetInputPort(port);

            Log.Info("Configured Receiver Rf.");
        }
        
        public override void ConfigurePowerServo(double targetPower, double paGain, double margin, double inputLoss, double outputLoss) //??
        {
            Log.Info($"Configure Power Servo...");
            ScpiCommand($"___");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Configured Power Servo successfully.");
        }

        public override void CreateTestId(double freq, double power, out string testId)
        {
            Log.Info("Creating test ID...");
            testId = $"Freq_{freq}MHz_Power_{power}dBm";
            Log.Info("Test ID created successfully.");
        }

        public override void Start(string testId = "DefaultTestId") //??
        {
            Log.Info($"Starting measurement...");
            ScpiCommand($"___");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Started measurement successfully.");
        }

        public override bool WaitForCompletion(int timeout = 2000)
        {
            Log.Info($"Waiting For Completion...");
            bool done = ScpiQuery<bool>("*OPC?"); // Wait for all operations to complete
            Log.Info("Waited For Completion successfully.");
            return done;
        }

        public override void ReadPowerServo(out double channelPower, out bool servoPass, out bool overload, out int servoCount, string testId = "DefaultTestId")
        {
            Log.Info($"Reading Power Servo...");

            //Results results = Measure();

            double[] chp1 = ScpiQuery<double[]>($":FETCh:{_measMode}1?");
            double[] chp2 = ScpiQuery<double[]>($":FETCh:{_measMode}2?");
            //Result.Columns = ["Input Frequency(Mhz)", "Input Power(dBm)", "Channel Power(dBm/100MHz)", "PSD(dBm/Hz)", "Trace(dBm/resBW)"];
            //Result.Columns = ["Input Frequency(Mhz)", "Input Power(dBm)", "Channel Power(dBm/100MHz)", "PSD(dBm/Hz)"];
            Result.Columns = new List<string> { "Input Frequency(Mhz)", "Input Power(dBm)", "Channel Power(dBm/100MHz)", "PSD(dBm/Hz)" };
            Result.CHPResult.CHP = chp1[0];
            Result.CHPResult.PSD = chp1[1];
            Result.CHPResult.Trace = chp2;

            channelPower = chp1[0];
            //Temp
            servoPass = true;
            overload = false;
            servoCount = 0;

            Log.Info("Read Power Servo successfully.");
        }

        public override void ReadAcp(out double[] acp, string testId = "DefaultTestId")
        {
            Log.Info($"Reading AC Power...");

            double[] acp1 = ScpiQuery<double[]>($":FETCh:ACPower1?");
            acp = acp1;

            Log.Info("Read AC Power successfully.");
        }

        public override void ReadEvm(out double[] evm, string testId = "DefaultTestId")
        {
            Log.Info($"Reading EVM...");

            ScpiCommand($":SENSe:EVM:CCARrier0:REPort:DB ON");
            double[] result = ScpiQuery<double[]>($":FETCh:{_measMode}1102?");
            Result.Columns = new List<string> { "Input Frequency(Mhz)", "Input Power(dBm)", "PUSCH EVM(dB)", "PUSCH DMRS EVM(dB)" };
            Result.EVMResult.PUSCH = result[0];
            Result.EVMResult.DMRS = result[3];
            evm = [result[0], result[3]];

            Log.Info("Read EVM successfully.");
        }


        public override void SetAcpOffsetFreq(double[] offsetFreq)
        {
            Log.Info($"Set Acp Offset Freq...");
            ScpiCommand($":SENSe:ACPower:OFFSet1:OUTer:LIST:FREQuency {string.Join(",", offsetFreq)}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Set Acp Offset Freq successfully.");
        }

        public override void SetAcpIntegrateBw(double[] offsetFreq)
        {
            Log.Info($"Set Acp Integrate Bw...");
            ScpiCommand($":SENSe:ACPower:OFFSet1:OUTer:LIST:BANDwidth:INTegration {offsetFreq}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Set Acp Integrate Bw successfully.");
        }

        public override void SetAcpAvgNumber(int avg)
        {
            Log.Info($"Set Acp Avg Number...");
            ScpiCommand($":SENSe:ACPower:AVERage:COUNt {avg}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Set Acp Avg Number successfully.");
        }


        public override void SetEvmAnalysisBoundary(string aBoundary = "SUB")
        {
            Log.Info("Setting Evm Analysis Boundary...");
            ScpiCommand($":SENSe:EVM:CCARrier0:TIME:ASBoundary {aBoundary}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Analysis Boundary successfully.");
        }

        public override void SetEvmMeasurementInterval(int interval = 1)
        {
            Log.Info("Setting Evm Measurement Interval...");
            ScpiCommand($":SENSe:EVM:CCARrier0:TIME:INTerval:SFRame {interval}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Measurement Interval successfully.");
        }

        public override void SetEvmMeasurementOffset(int offset = 0)
        {
            Log.Info("Setting Evm Measurement Offset...");
            ScpiCommand($":SENSe:EVM:CCARrier0:TIME:OFFSet:SFRame {offset}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Measurement Offset successfully.");
        }

        public override void SetEvmResultLength(int len = 1)
        {
            Log.Info("Setting Evm Result Length...");
            ScpiCommand($":SENSe:EVM:CCARrier0:TIME:LENGth:RESult {len}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Result Length successfully.");
        }

        public override void SetEvmSamplingBoundary(string sBoundary = "SUB") //??
        {
            Log.Info("Setting Evm Sampling Boundary...");
            ScpiCommand($"___");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Sampling Boundary successfully.");
        }

        public override void SetEvmSearchLength(double len = 1.0e-3)
        {
            Log.Info("Setting Evm Search Length...");
            ScpiCommand($":SENSe:EVM:CCARrier0:TIME:LENGth:SEARch {len}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Search Length successfully.");
        }

        public override void SetEvmStartingSubframe(int sub = 0)
        {
            Log.Info("Setting Evm Starting Subframe...");
            ScpiCommand($":SENSe:EVM:CCARrier0:TIME:OFFSet:SFRame {sub}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Starting Subframe successfully.");
        }

        public override void SetEvmBw(string bw = "B100M")
        {
            Log.Info("Setting Evm Bandwidth...");
            ScpiCommand($":SENSe:CCARrier0:RADio:STANdard:BANDwidth {bw}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Bandwidth successfully.");
        }

        public override void SetEvmCellIdentity(int id = 0)
        {
            Log.Info("Setting Evm Cell Identity...");
            ScpiCommand($":SENSe:EVM:CCARrier0:CID {id}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Cell Identity successfully.");
        }

        public override void SetEvmFreqOffset(double offset = 0.0)
        {
            Log.Info("Setting Evm Frequency Offset...");
            ScpiCommand($":SENSe:CCARrier0:FREQuency:OFFSet {offset}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Frequency Offset successfully.");
        }

        public override void SetEvmRbLength(int len = 273) //??
        {
            Log.Info("Setting Evm RB Length...");
            ScpiCommand($"___");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm RB Length successfully.");
        }

        public override void SetEvmRbStart(int start = 0) //??
        {
            Log.Info("Setting Evm RB Start...");
            ScpiCommand($"___");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm RB Start successfully.");
        }

        public override void SetEvmScs(string scs = "SCS30k")
        {
            Log.Info("Setting Evm SCS...");
            ScpiCommand($":SENSe:EVM:CCARrier0:RGRid:{scs}:STATe ON");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm SCS successfully.");
        }

        public override void SetEvmPuschMcsIdx(int idx = 20)
        {
            Log.Info("Setting Evm PUSCH MCS Index...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:MCS {idx}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH MCS Index successfully.");
        }

        public override void SetEvmPuschMcsTableName(string name = "TABLe2")
        {
            Log.Info("Setting Evm PUSCH MCS Table Name...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:MCS:TABLe {name}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH MCS Table Name successfully.");
        }

        public override void SetEvmPuschTopModScheme(string scheme = "QAM256")
        {
            Log.Info("Setting Evm PUSCH Top Modulation Scheme...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:MODulation {scheme}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH Top Modulation Scheme successfully.");
        }

        public override void SetEvmPuschRbLength(string len = "RB16")
        {
            Log.Info("Setting Evm PUSCH RB Length...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:RBG:SIZE {len}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH RB Length successfully.");
        }

        public override void SetEvmPuschRbStart(int start = 0)
        {
            Log.Info("Setting Evm PUSCH RB Start...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:RB:OFFSet {start}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH RB Start successfully.");
        }

        public override void SetEvmPuschSlotRanges(string ranges = "0,20")
        {
            Log.Info("Setting Evm PUSCH Slot Ranges...");
            ScpiCommand($":SENSe:EVM:CCARrier05:PUSCh1:SLOT:ALLocated {ranges}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH Slot Ranges successfully.");
        }

        public override void SetEvmPuschSlotFormat(string format = "SF1")
        {
            Log.Info("Setting Evm PUSCH Slot Format...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:SLOT:FORMat {format}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH Slot Format successfully.");
        }

        public override void SetEvmPuschFirstSymbolIdx(int idx = 0)
        {
            Log.Info("Setting Evm PUSCH First Symbol Index...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:SYMBol:FIRSt {idx}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH First Symbol Index successfully.");
        }

        public override void SetEvmPuschLastSymbolIdx(int idx = 13)
        {
            Log.Info("Setting Evm PUSCH Last Symbol Index...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh13:SYMBol:LAST {idx}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH Last Symbol Index successfully.");
        }

        public override void SetEvmPuschRAScheme(string scheme = "TYPE1")
        {
            Log.Info("Setting Evm PUSCH RA Scheme...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:RATYpe {scheme}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH RA Scheme successfully.");
        }

        public override void SetEvmPuschRnti(int rnti = 1)
        {
            Log.Info("Setting Evm PUSCH RNTI...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:RNTI {rnti}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH RNTI successfully.");
        }

        public override void SetEvmPuschTPrecodingEnabled(bool enable = false)
        {
            Log.Info("Setting Evm PUSCH T-Precoding Enabled...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:TPRecoding:STATe {(enable ? 1 : 0)}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH T-Precoding Enabled successfully.");
        }

        public override void SetEvmPuschDmrsPowerBoosting(int boost = 0)
        {
            Log.Info("Setting Evm PUSCH DMRS Power Boosting...");
            ScpiCommand($":SENSe:EVM:CCARrier:PUSCh1:DMRS:POWer {boost}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH DMRS Power Boosting successfully.");
        }

        public override void SetEvmPuschDmrsTAPos(int pos = 2)
        {
            Log.Info("Setting Evm PUSCH DMRS TA Position...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:DMRS:TAPos {pos}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH DMRS TA Position successfully.");
        }

        public override void SetEvmPuschDmrsAddPos(int pos = 0)
        {
            Log.Info("Setting Evm PUSCH DMRS Additional Position...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:DMRS:ADDPos {pos}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH DMRS Additional Position successfully.");
        }

        public override void SetEvmPuschDmrsMap(string map = "TYPEA")
        {
            Log.Info("Setting Evm PUSCH DMRS Map...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:PUSCh:MAP {map}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH DMRS Map successfully.");
        }

        public override void SetEvmPuschDmrsConfig(string config = "TYPE1")
        {
            Log.Info("Setting Evm PUSCH DMRS Config...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:DMRS:CONFigure {config}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH DMRS Config successfully.");
        }

        public override void SetEvmPuschAntennaPortsConfigId(int id = 0)
        {
            Log.Info("Setting Evm PUSCH Antenna Ports Config ID...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:ANTenna:PORT:INDex {id}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm PUSCH Antenna Ports Config ID successfully.");
        }

        public override void SetEvmDCSubcarrierIgnored(bool enable = true)
        {
            Log.Info("Setting Evm DC Subcarrier Ignored...");
            ScpiCommand($":SENSe:EVM:CCARrier0:DC:PUNCture {(enable ? 1 : 0)}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm DC Subcarrier Ignored successfully.");
        }

        public override void SetEvmSymbolPhaseCompensationSource(bool enable = false, double freq = 0)
        {
            Log.Info("Setting Evm Symbol Phase Compensation Source...");
            ScpiCommand($":SENSe:EVM:CCARrier0:PHASe:COMPensation:AUTO {(enable ? 1 : 0)}");
            ScpiCommand($":SENSe:EVM:CCARrier0:PHASe:COMPensation:FREQuency {freq}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Symbol Phase Compensation Source successfully.");
        }

        public override void SetEvmAmpTrackingEnabled(bool enable = true)
        {
            Log.Info("Setting Evm Amplitude Tracking Enabled...");
            ScpiCommand($":SENSe:EVM:CCARrier0:TRACk:AMPLitude {(enable ? 1 : 0)}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Amplitude Tracking Enabled successfully.");
        }

        public override void SetEvmPhaseTrackingEnabled(bool enable = true)
        {
            Log.Info("Setting Evm Phase Tracking Enabled...");
            ScpiCommand($":SENSe:EVM:CCARrier0:TRACk:PHASe {(enable ? 1 : 0)}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Phase Tracking Enabled successfully.");
        }
        
        public override void SetEvmTrackingRef(string track = "RS")
        {
            Log.Info("Setting Evm Tracking Reference...");
            ScpiCommand($":SENSe:EVM:CCARrier0:TRACk:MODE {track}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Tracking Reference successfully.");
        }

        public override void SetEvmEqualizationRef(string eq = "RSD")
        {
            Log.Info("Setting Evm Equalization Reference...");
            ScpiCommand($":SENSe:EVM:CCARrier0:EQUalizer:TRAining {eq}");
            ScpiQuery("*OPC?");
            Log.Info("Set Evm Equalization Reference successfully.");
        }


        // ADDITIONS

        public override void SetDuplexMode(string dmode = "FDD")
        {
            Log.Info("Setting Duplex Mode...");
            ScpiCommand($":SENSe:RADio:STANdard:PRESet:DMODe {dmode}");
            ScpiCommand($":SENSe:RADio:STANdard:PRESet:IMMediate"); //needs ApplyPreset
            ScpiQuery("*OPC?");
            Log.Info("Set Duplex Mode successfully.");
        }

        public override void SetFrameTrigger(bool enable = true)
        {
            Log.Info("Setting Frame Trigger...");
            ScpiCommand($":SENSe:EVM:CCARrier0:FRAMe:TRIGger {(enable ? 1 : 0)}");
            ScpiQuery("*OPC?");
            Log.Info("Set Frame Trigger successfully.");
        }

        public override void SetAutoTimingAdjustment(bool enable = false)
        {
            Log.Info("Setting Auto Timing Adjustment...");
            ScpiCommand($":SENSe:PVTime:TIMing:REFerence:AUTO {(enable ? 1 : 0)}");
            ScpiQuery("*OPC?");
            Log.Info("Set Auto Timing Adjustment successfully.");
        }

        public override void SetTriggerHoldoff(double time = 0.004, bool enable = false, string type = "NORMal")
        {
            Log.Info("Setting Trigger Holdoff...");            
            ScpiCommand($":TRIGger:SEQuence:HOLDoff {time}");
            ScpiCommand($":TRIGger:SEQuence:HOLDoff:STATe {(enable ? 1 : 0)}");
            ScpiCommand($":TRIGger:SEQuence:HOLDoff:TYPE {type}");
            ScpiQuery("*OPC?");
            Log.Info("Set Trigger Holdoff successfully.");
        }


        //public override void Edits()
        //{
        //    Log.Info("EDITs...");

        //    ScpiCommand($":SENSe:RADio:STANdard:PRESet:DMODe FDD");
        //    ScpiCommand($":SENSe:RADio:STANdard:PRESet:IMMediate");

        //    ScpiCommand($":SENSe:RADio:STANdard:DIRection ULINk"); //SetUplink
        //    ScpiCommand($":OUTPut:MODulation:STATe ON"); //SetModulation

        //    ScpiCommand($":SENSe:EVM:CCARrier0:FRAMe:TRIGger 1");

        //    ScpiCommand($":SENSe:EVM:CCARrier0:PHASe:COMPensation:AUTO 0"); //SetEvmSymbolPhaseCompensationSource
        //    ScpiCommand($":SENSe:EVM:CCARrier0:PHASe:COMPensation:FREQuency 0");

        //    ScpiCommand($":SENSe:PVTime:ULINk:POFF:WIDTh 0.001"); //PRESET - try not include?
        //    ScpiCommand($":SENSe:PVTime:TIMing:REFerence:AUTO 0");

        //    ScpiCommand($":TRIGger:SEQuence:HOLDoff 0.004");
        //    ScpiCommand($":TRIGger:SEQuence:HOLDoff:STATe 0");
        //    ScpiCommand($":TRIGger:SEQuence:HOLDoff:TYPE NORMal");

        //    ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:MCS:TABLe TABLe2"); //SetEvmPuschMcsTableName
        //    ScpiCommand($":SENSe:EVM:CCARrier0:PUSCh1:MCS 20"); //SetEvmPuschMcsIdx

        //    ScpiQuery("*OPC?");
        //    Log.Info("EDITS done successfully.");
        //}

    }
}
