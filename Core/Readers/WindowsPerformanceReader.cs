using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Core.Abstractions;
using SystemPerformanceChecker.Models;

namespace SystemPerformanceChecker.Core.Readers
{
    [SupportedOSPlatform("windows")]
    public sealed class WindowsPerformanceReader : IPerformanceReader
    {
        private bool _isDisposed = false;
        private bool _isMemory;
        private readonly PerformanceCounter _performanceCounter;

        private readonly PerformanceCounterCategory _performanceCounterCategory;
        private readonly string _processCounterName;

        private Dictionary<string, CounterSample> _lastSamples;
        private Dictionary<string, CounterSample> _currentSamples;
        private readonly Dictionary<string, float> _sortedProcessValues;

        private readonly string[] _ignoredProcesses = [
            "_Total",
            "Memory Compression",

            ];

        public WindowsPerformanceReader(string categoryName = "PhysicalDisk", string counterName = "% Disk Time", string instanceName = "_Total", string processCounterName = "IO Data Bytes/sec")
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(categoryName);
            ArgumentException.ThrowIfNullOrWhiteSpace(counterName);
            if(categoryName != "Memory") ArgumentException.ThrowIfNullOrWhiteSpace(instanceName);
            ArgumentException.ThrowIfNullOrWhiteSpace(processCounterName);

            _performanceCounter = new PerformanceCounter(categoryName, counterName, instanceName);

            InstanceDataCollection initialData;
            try
            {
                _performanceCounter.NextValue();
                _performanceCounterCategory = new PerformanceCounterCategory("Process");

                _processCounterName = processCounterName;
                initialData = _performanceCounterCategory.ReadCategory()[_processCounterName] ?? throw new InvalidOperationException();

                int _initialSize = initialData.Count + 32;
                _lastSamples = new Dictionary<string, CounterSample>(_initialSize);
                _currentSamples = new Dictionary<string, CounterSample>(_initialSize);
                _sortedProcessValues = new Dictionary<string, float>(_initialSize);

                _isMemory = categoryName == "Memory";

                foreach (InstanceData item in initialData.Values)
                {
                    _lastSamples[item.InstanceName] = item.Sample;

                }

            }

            catch
            {
                _performanceCounter.Dispose();
                throw;

            }

        }

        public PerformanceInfo GetPerformanceInfo()
        {
            ObjectDisposedException.ThrowIf(_isDisposed, this);

            string topName;
            float? topValue;

            float? performanceValue;
            try
            {
                float rawValue = _performanceCounter.NextValue();

                if (float.IsFinite(rawValue) && rawValue>=0f) performanceValue = MathF.Round(rawValue, 2);

                else performanceValue = null;

            }

            catch(Exception err) when (err is Win32Exception or InvalidOperationException)
            {
                performanceValue = null;

            }

            (topName, topValue) = GetTopProcess();

            return new PerformanceInfo(DateTime.UtcNow, performanceValue, topName, topValue);

        }

        public (string Name, float? Value) GetTopProcess()
        {
            _currentSamples.Clear();
            _sortedProcessValues.Clear();

            string topName = "Unknown";
            float? topValue = 0f;

            InstanceDataCollection? currentData;

            try
            {
                currentData = _performanceCounterCategory.ReadCategory()[_processCounterName] ?? throw new InvalidOperationException();

            }

            catch (InvalidOperationException)
            {
                return ("@InvalidOperationError", null);

            }

            catch (Win32Exception)
            {
                return ("@Win32Error", null);

            }

            catch (UnauthorizedAccessException)
            {
                return ("@AccessError", null);

            }

            foreach (InstanceData item in currentData.Values)
            {
                string itemName = item.InstanceName;

                float processValue = 0;
                int indexOfHash = itemName.IndexOf('#');
                string sortedName = indexOfHash > 0 ? itemName[..indexOfHash] : itemName;

                _currentSamples[itemName] = item.Sample;

                if (_isMemory)
                {
                    processValue = item.Sample.RawValue;

                }

                else
                {
                    if (_lastSamples.TryGetValue(itemName, out CounterSample lastSample) && item.Sample.RawValue > lastSample.RawValue)
                    {
                        processValue = CounterSample.Calculate(lastSample, item.Sample);

                    }

                }

                if(processValue > 0) _sortedProcessValues[sortedName] = _sortedProcessValues.GetValueOrDefault(sortedName) + processValue;

            }

            foreach ((string processName, float processValue) in _sortedProcessValues)
            {
                if (processValue > topValue && !_ignoredProcesses.Contains(processName))
                {
                    topName = processName;
                    topValue = processValue;

                }

            }

            if (topName == "Unknown") topValue = null;

            (_lastSamples, _currentSamples) = (_currentSamples, _lastSamples);

            return (topName, topValue);

        }

        public void Dispose()
        {
            if (_isDisposed) return;

            _isDisposed = true;
            _performanceCounter.Dispose();

        }

    }

}
