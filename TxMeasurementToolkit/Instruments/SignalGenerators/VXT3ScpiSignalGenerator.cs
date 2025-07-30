using OpenTap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TxMeasurementToolkit.Instruments.SignalAnalyzers;
using TxMeasurementToolkit.Instruments.SignalGenerators;

namespace TxMeasurementToolkit.Instruments.SignalGenerators
{
    [Display("VXT3 Signal Generator", Group: "TxMeasurementToolkit/Instruments/SignalGenerators", Description: "Keysight VXT3 Signal Generator")]
    public class VXT3ScpiSignalGenerator : BaseClassScpiSignalGenerator
    {

        public VXT3ScpiSignalGenerator()
        {
            // Additional initialization for the class constructor, if needed.
            Log.Info("Successfully instantiated VXT3ScpiSignalGenerator class.");
        }

        
        public override void Initialize()
        {
            Log.Info("Starting initialization of VXT3 Signal Generator...");

            // CHP setup
            ScpiCommand(":INST:CONF:NR5G:CHP");

            ScpiCommand(":SYSTem:PRESet");
            //ScpiCommand(":SOUR:RAD:ARB:TRIG KEY");
            //ScpiCommand(":SOUR:RAD:ARB:STAT OFF");
            //ScpiCommand(":OUTPut:MODulation:STATe OFF");
            //ScpiCommand(":SOURce:RF1:CORRection:BLOCk1:STATe ON"); // BlockA corrections are enabled by default on preset
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Initialization of VXT3 Signal Generator completed successfully.");
        }

        public override void LoadARBMemory(string path, string name)
        {
            Log.Info($"Loading wfm file into ARB memory...");
            ScpiCommand($":SOURce:RADio:ARB:LOAD \"{path}\"");
            ScpiCommand($":SOURce:RADio:ARB:WAVeform \"{name}\"");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("wfm file successfully loaded into ARB memory.");
        }

        public override void SetARB(bool arb)
        {
            if (arb)
            {
                Log.Info($"Turning ON the ARB...");
                ScpiCommand($":SOURce:RADio:ARB:STATe ON");
            }
            else
            {
                Log.Info($"Turning OFF the ARB...");
                ScpiCommand($":SOURce:RADio:ARB:STATe OFF");
            }
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("ARB set successfully.");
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
            Log.Info($"Setting frequency to {frequencyMHz} MHz...");
            ScpiCommand($":SOURce:FREQuency {frequencyMHz} MHz");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Frequency set successfully.");
        }

        public override void SetPower(double powerDbm)
        {
            Log.Info($"Setting power to {powerDbm} dBm...");
            ScpiCommand($"SOURce:POWer {powerDbm} dBm");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Power set successfully.");
        }

        //public override void SetSourcePort(string portName)
        //{
        //    Log.Info($"SetSourcePort called with port '{portName}' — not yet implemented.");
        //    // TODO: Implement for MXG multi-channel support
        //}

        //public override void ClearFlatness()
        //{
        //    Log.Info("Clearing all flatness tables...");
        //    ScpiCommand(":SOURce:CORRection:FLATness:PRESet");
        //    ScpiQuery("*OPC?"); // Wait for all operations to complete
        //    Log.Info("Flatness tables cleared.");
        //}

        public override void EnableSourceCw()
        {
            Log.Info("Enabling CW output...");
            ScpiCommand(":OUTPut:STATe ON");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("CW output enabled.");
        }

        public override void DisableSourceCw()
        {
            Log.Info("Disabling CW output...");
            ScpiCommand(":OUTPut:STATe OFF");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("CW output disabled.");
        }


        // NEW
        
        public override void ConfigureInternalLoopbackTrigger(bool enable, double triggerDelay)
        {
            Log.Info("Configuring Internal Loopback Trigger...");
            
            if (enable)
            {
                ScpiCommand(":TRIGger:SEQuence:INTernal:SOURce:OUTPut PARB");
                ScpiCommand(":TRIGger:SEQuence:INTernal:SOURce:OUTPut:POLarity POSitive");
                ScpiCommand(":TRIGger:SOURce INTernal");
                ScpiCommand(":SENSe:SWEep:EGATe:SOURce INTernal");
                ScpiCommand($":TRIGger:SEQuence:INTernal:DELay {triggerDelay}");
                ScpiQuery("*OPC?"); // Wait for all operations to complete
            }
                        
            Log.Info("Configured Internal Loopback Trigger.");
        }
        public override void ConfigureSourceRf(bool outputEnable, double frequency = 1e9, double power = 0.0, OutputPort port = OutputPort.RfOut)
        {
            Log.Info("Configuring Source Rf...");

            if (outputEnable)
            {
                EnableSourceCw();
            }            
            SetFrequency(frequency);
            SetPower(power);
            //SetOutputPort(port);

            Log.Info("Configured Source Rf.");
        }

    }
}

