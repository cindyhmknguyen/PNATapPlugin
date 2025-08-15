using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;

namespace PNATapPlugin.Instruments.NetworkAnalyzers
{
    [Display("N5247B PNA-X Network Analyzer", Group: "PNATapPlugin/Instruments/NetworkAnalyzers", Description: "Keysight N5247B PNA-X Network Analyzer")]
    public class N5247BScpiNetworkAnalyzer : BaseClassScpiNetworkAnalyzer
    {
        public N5247BScpiNetworkAnalyzer()
        {
            // Additional initialization for the class constructor, if needed.
            Log.Info("Successfully instantiated N5247BScpiNetworkAnalyzer class.");
        }

        public override void Preset()
        {
            Log.Info("Presetting the instrument...");
            ScpiCommand($"SYST:FPR");
            Log.Info("Instrument preset successfully.");
        }

        public override void AddWindow()
        {
            Log.Info("Adding a window...");
            ScpiCommand($"DISP:WIND:STAT 1");
            Log.Info("Window added successfully.");
        }

        public override int CheckForErrors()
        {
            Log.Info("Checking for errors...");
            int errors = int.Parse(ScpiQuery($"SYST:ERR:COUN?"));
            Log.Info("Errors checked successfully.");
            return errors;
        }

        public override void CreateMeasurement(string measType)
        {
            Log.Info("Creating measurement...");
            ScpiCommand($"CALC1:MEAS1:DEF '{measType}");
            Log.Info("Measurement created successfully.");
        }

        public override void DisplayMeasurement(int window)
        {
            Log.Info("Displaying measurement...");
            ScpiCommand($"DISP:MEAS1:FEED {window}");
            Log.Info("Measurement displayed successfully.");
        }

        public override void SweepOnHold()
        {
            Log.Info("Putting Sweep in Hold mode ...");
            ScpiCommand($"SENS1:SWEep:MODE HOLD");
            Log.Info("Sweep put in Hold mode successfully.");
        }

        public override void SetSweepPoints(int points)
        {
            Log.Info("Setting number of sweep points...");
            ScpiCommand($"SENS1:SWEep:POINts {points}");
            Log.Info("Number of sweep points set successfully.");
        }

        public override void SetStartFreq(double start)
        {
            Log.Info("Setting start frequency...");
            ScpiCommand($"SENS1:FREQuency:STARt {start}");
            Log.Info("Start frequency set successfully.");
        }

        public override void SetStopFreq(double stop)
        {
            Log.Info("Setting stop frequency...");
            ScpiCommand($"SENS1:FREQuency:STOP {stop}"); 
            Log.Info("Stop frequency set successfully.");
        }

        public override void SweepSingle()
        {
            Log.Info("Taking a sweep...");
            ScpiCommand($"SENS1:SWEep:MODE SING"); // Sweep mode is SINGle so this takes a single sweep
            Log.Info("Sweep taken successfully.");
        }

        public override void WaitForCompletion()
        {
            Log.Info("Waiting for completion...");
            ScpiQuery("*OPC?");
            Log.Info("Waited for completion successfully.");
        }

        public override float[] FetchData()
        {
            Log.Info("Fetching measurement results...");
            float[] traceData = ScpiQuery<float[]>("CALC1:MEAS:DATA:FDATa?");
            Log.Info("Measurement results fetched successfully.");
            return traceData;
        }
    }
}

