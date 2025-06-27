using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using OpenTap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TxMeasurementToolkit.Instruments.SignalAnalyzers
{
    [Display("E6680A Signal Analyzer", Group: "TXMeasurementToolkit/Instruments/SignalAnalyzers", Description: "Keysight E6680A Signal Analyzer")]
    public class E6680AScpiSignalAnalyzer : BaseClassScpiSignalAnalyzer
    {
        private string _measMode = "CHP";
        
        public E6680AScpiSignalAnalyzer()
        {
            // Additional initialization for the class constructor, if needed.
            Log.Info("Successfully instantiated E6680AScpiSignalAnalyzer class.");
        }


        public override void Initialize()
        {
            Log.Info("Starting initialization of E6680A Signal Analyzer...");

            // CHP setup
            //ScpiCommand(":INST:CONF:NR5G:CHP");

            ScpiCommand(":SYSTem:PRESet");
            //ScpiCommand(":OUTPut ON");
            //ScpiCommand(":OUTPut:MODulation:STATe OFF");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info($"Mode: {_measMode}");
            _measMode = ScpiQuery<string>(":CONF?");
            Log.Info($"Mode: {_measMode}");
            Log.Info("Initialization of E6680A Signal Analyzer completed successfully.");
        }

        public override string GetMode()
        {
            Log.Info("Getting measurement mode...");
            //string mode = ScpiQuery<string>(":CONF?");
            string mode = _measMode;
            Log.Info($"Mode: {_measMode}");
            Log.Info("Measurement mode obtained successfully.");
            return mode;
        }

        public override void SetMode(string mode)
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
            ScpiCommand($":SENSe:FREQuency:CENTer {frequencyMHz} MHz");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Output frequency set successfully.");
        }

        public override void SetPower(double powerDbm)
        {
            Log.Info($"Setting output power to {powerDbm} dBm...");
            ScpiCommand($":SENSe:POWer:RF:RANGe {powerDbm} dBm");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Output power set successfully.");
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

        public override double[] Measure()
        {
            Log.Info($"Measuring {_measMode}...");

            ScpiCommand($":INIT:IMMediate"); // Software-triggering a capture

            //ScpiQuery($":FETCh:CHPower1?");
            double[] result;
            if (_measMode == "CHP")
            {
                result = ScpiQuery<double[]>($":FETCh:{_measMode}1?");
                //ScpiQuery($":MEASure:CHPower1?");
                //ScpiQuery($":READ:CHP1?");
            } else if (_measMode == "EVM")
            {
                result = ScpiQuery<double[]>($":FETCh:{_measMode}1102?");
            } else
            {
                result = [];
            }
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            //Log.Info($"Channel power measured successfully.");
            Log.Info($"{_measMode} measured successfully: {result}");
            return result;
        }
    }
}
