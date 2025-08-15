using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PNATapPlugin.Instruments.NetworkAnalyzers;
using OpenTap;
using OpenTap.Metrics;
using OpenTap.Metrics.AssetDiscovery;

namespace PNATapPlugin.Instruments.NetworkAnalyzers
{
    public abstract class BaseClassScpiNetworkAnalyzer : ScpiInstrument, INetworkAnalyzer
    {
        protected BaseClassScpiNetworkAnalyzer()
        {
            // No need to pass a visaAddress variable explicitly to this class constructor.
            // BaseClassScpiPowerSensor inherits from the OpenTap ScpiInstrument class, which automatically exposes
            // a user input field for VISA Address in the KS8400 GUI.
        }
        public abstract void Preset();
        public abstract void AddWindow();
        public abstract int CheckForErrors();
        public abstract void CreateMeasurement(string measType);
        public abstract void DisplayMeasurement(int window);
        public abstract void SweepOnHold();
        public abstract void SetSweepPoints(int points);
        public abstract void SetStartFreq(double start);
        public abstract void SetStopFreq(double stop);
        public abstract void SweepSingle();
        public abstract void WaitForCompletion();
        public abstract float[] FetchData();
    }
}
