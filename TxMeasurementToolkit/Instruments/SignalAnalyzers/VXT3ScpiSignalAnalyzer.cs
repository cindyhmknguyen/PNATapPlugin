using OpenTap;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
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
            ScpiCommand(":SENSe:RADio:STANdard:DIRection ULINk");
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
            ScpiCommand(":SENSe:RADio:STANdard:PRESet:IMMediate");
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

            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Got Arb Information successfully.");
        }

        public override void CalculatePAPR(double rms, out double papr)
        {
            Log.Info("Calculating PAPR...");
            papr = -20 * Math.Log10(rms);
            Log.Info("PAPR calculated successfully.");
        }


        public override void SetPowerServoSampleRate(double sampleRate)  //??
        {
            Log.Info($"Setting Power Servo Sample Rate to {sampleRate} Hz...");
            ScpiCommand($"___");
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
            ScpiCommand($":SENSe:WAVeform:DIF:FILTer:BANDTriggerTypewidth filterBw");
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
            //OptimizeRange();
            SetRange(power, 10);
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
            testId = $"Freq_{freq / 1e6}MHz_Power_{power}dBm";
            Log.Info("Test ID created successfully.");
        }

        public override void Start(string testId = "DefaultTestId") //??
        {
            Log.Info($"Starting measurement...");
            ScpiCommand($"___");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Started measurement successfully.");
        }

        public override bool WaitForCompletion(int timeoutMs = 2000)
        {
            Log.Info($"Waiting For Completion...");
            bool done = ScpiQuery<bool>("*OPC?"); // Wait for all operations to complete
            Log.Info("Waited For Completion successfully.");
            return done;
        }

        public override void ReadPowerServo(out double channelPower, out bool servoPass, out bool overload, out int servoCount, string testId = "DefaultTestId")
        {
            Log.Info($"Reading Power Servo...");

            Results results = Measure();
            channelPower = results.CHPResult.CHP;
            //Temp
            servoPass = true;
            overload = false;
            servoCount = 0;

            Log.Info("Read Power Servo successfully.");
        }


    }
}
