using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CWMeasurementToolkit.Instruments.PowerSensors;
using OpenTap;
using OpenTap.Metrics;
using OpenTap.Metrics.AssetDiscovery;

namespace CWMeasurementToolkit.Instruments.PowerSensors
{
    public abstract class BaseClassScpiPowerSensor : ScpiInstrument, IPowerSensor
    {
        protected BaseClassScpiPowerSensor()
        {
            // No need to pass a visaAddress variable explicitly to this class constructor.
            // BaseClassScpiPowerSensor inherits from the OpenTap ScpiInstrument class, which automatically exposes
            // a user input field for VISA Address in the KS8400 GUI.
        }
        public abstract void Initialize();
        public abstract void SetAveragingAuto();
        public abstract void SetContinuousMeasMode(string measMode);
        public abstract void SetFrequency(double frequency);
        public abstract void SetModePowerAvg();
        public abstract void SetUnits(string units);
        public abstract void DisableCorrections();
        public abstract double MeasurePower();
        public abstract void ZeroPowerSensor();
    }
}
