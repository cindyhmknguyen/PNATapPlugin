using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PNATapPlugin.Instruments.NetworkAnalyzers;

namespace PNATapPlugin.Instruments.NetworkAnalyzers
{
    public interface INetworkAnalyzer
    {
        void Preset();
        void AddWindow();
        int CheckForErrors();
        void CreateMeasurement(string measType);
        void DisplayMeasurement(int window);
        void SweepOnHold();
        void SetSweepPoints(int points);
        void SetStartFreq(double start);
        void SetStopFreq(double stop);
        void SweepSingle();
        void WaitForCompletion();
        float[] FetchData();
    }
}

