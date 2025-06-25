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
        private string MeasMode = "CHP";
        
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
            Log.Info($"Mode: {MeasMode}");
            MeasMode = ScpiQuery<string>(":CONF?");
            Log.Info($"Mode: {MeasMode}");
            Log.Info("Initialization of E6680A Signal Analyzer completed successfully.");
        }

        public override string GetMode()
        {
            Log.Info("Getting measurement mode...");
            //string mode = ScpiQuery<string>(":CONF?");
            string mode = MeasMode;
            Log.Info($"Mode: {MeasMode}");
            Log.Info("Measurement mode obtained successfully.");
            return mode;
        }

        public override void SetModeCHP()
        {
            Log.Info("Setting measurement mode to CHP...");
            ScpiCommand(":INST:CONF:NR5G:CHP");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            MeasMode = "CHP";
            Log.Info("Measurement mode set to CHP successfully.");
        }

        public override void SetModeEVM()
        {
            Log.Info("Setting measurement mode to EVM...");
            ScpiCommand(":INST:CONF:NR5G:EVM");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            MeasMode = "EVM";
            Log.Info("Measurement mode set to EVM successfully.");
        }

        public override void SetOutputPort(int port)
        {
            Log.Info($"Setting output port to RFIO{port}...");
            ScpiCommand($":SENSe:FEED:RF:PORT:OUTPut RFIO{port}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Output port set successfully.");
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

        public override double[] Measure()
        {
            Log.Info($"Measuring {MeasMode}...");
            //ScpiQuery($":FETCh:CHPower1?");
            double[] result;
            if (MeasMode == "CHP")
            {
                result = ScpiQuery<double[]>($":FETCh:{MeasMode}1?");
                //ScpiQuery($":MEASure:CHPower1?");
                //ScpiQuery($":READ:CHP1?");
            } else if (MeasMode == "EVM")
            {
                result = ScpiQuery<double[]>($":FETCh:{MeasMode}1102?");
            } else
            {
                result = [];
            }
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            //Log.Info($"Channel power measured successfully.");
            Log.Info($"{MeasMode} measured successfully: {result}");
            return result;
        }
    }
}
