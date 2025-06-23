using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TxMeasurementToolkit.Instruments.SignalGenerators;
using OpenTap;

namespace TxMeasurementToolkit.Instruments.SignalGenerators
{
    [Display("MXG N5186A Signal Generator", Group: "TxMeasurementToolkit/Instruments/SignalGenerators", Description: "Keysight MXG N5186A Vector Signal Generator")]
    public class MXGSeriesN5186AScpiSignalGenerator : BaseClassScpiSignalGenerator
    {
        public MXGSeriesN5186AScpiSignalGenerator()
        {
            // Additional initialization for the class constructor, if needed.
            Log.Info("Successfully instantiated MXGSeriesN5186AScpiSignalGenerator class.");
        }

        public override void Initialize()
        {
            Log.Info("Starting initialization of MXG Signal Generator...");
            ScpiCommand(":SYSTem:PRESet");
            ScpiCommand(":SOUR:RAD:ARB:TRIG KEY");
            ScpiCommand("SOUR:RAD:ARB:STAT OFF");
            ScpiCommand("OUTPut:MODulation:STATe OFF");
            ScpiCommand(":SOURce:RF1:CORRection:BLOCk1:STATe ON"); // BlockA corrections are enabled by default on preset
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Initialization of MXG Signal Generator completed successfully.");
        }

        public override void SetAmplitudeCorrections(string userCorrectionsFilePath, int rfChannelNumber)
        {
            Log.Info($"Applying user corrections from '{userCorrectionsFilePath}' to RF{rfChannelNumber}...");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk1:STATe OFF");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk1:FILE \"{userCorrectionsFilePath}\"");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk1:APPLy EMBedding");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk1:STATe ON");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:STATe ON");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("User corrections applied successfully.");
        }

        public override void SetFixtureCorrections(string fixtureCorrectionsFilePath, int rfChannelNumber)
        {
            Log.Info($"Applying fixture corrections from '{fixtureCorrectionsFilePath}' to RF{rfChannelNumber}...");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk:CLEar:FIXTure");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk:ADD:FIXTure");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk2:STATe OFF");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk2:FILE \"{fixtureCorrectionsFilePath}\"");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk2:APPLy DEEMbedding");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:BLOCk2:STATe ON");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:STATe ON");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Fixture corrections applied successfully.");
        }

        public override void SetDutCorrections(string dutCorrectionsFilePath, int rfChannelNumber)
        {
            Log.Info($"Applying DUT corrections from '{dutCorrectionsFilePath}' to RF{rfChannelNumber}...");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:RCOefficient:ENABle OFF");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:RCOefficient:FILE \"{dutCorrectionsFilePath}\"");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:RCOefficient:ENABle ON");
            ScpiCommand($":SOURce:RF{rfChannelNumber}:CORRection:STATe ON");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("DUT corrections applied successfully.");
        }

        public override void SetFrequency(double frequencyMHz)
        {
            Log.Info($"Setting frequency to {frequencyMHz} MHz...");
            ScpiCommand(":SOURce:FREQuency:MODE CW");
            ScpiCommand($":SOURce:FREQuency:CW {frequencyMHz}MHz");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Frequency set successfully.");
        }

        public override void SetPower(double powerDbm)
        {
            Log.Info($"Setting output power to {powerDbm} dBm...");
            ScpiCommand($"SOURce:POWer:LEVel {powerDbm}");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Output power set successfully.");
        }

        public override void SetSourcePort(string portName)
        {
            Log.Info($"SetSourcePort called with port '{portName}' — not yet implemented.");
            // TODO: Implement for MXG multi-channel support
        }

        public override void ClearFlatness()
        {
            Log.Info("Clearing all flatness tables...");
            ScpiCommand(":SOURce:CORRection:FLATness:PRESet");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("Flatness tables cleared.");
        }

        public override void EnableSourceCw()
        {
            Log.Info("Enabling CW output...");
            ScpiCommand("OUTPut:STATe ON");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("CW output enabled.");
        }

        public override void DisableSourceCw()
        {
            Log.Info("Disabling CW output...");
            ScpiCommand("OUTPut:STATe OFF");
            ScpiQuery("*OPC?"); // Wait for all operations to complete
            Log.Info("CW output disabled.");
        }
    }
}

