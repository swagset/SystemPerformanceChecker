using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Core.Abstractions;
using SystemPerformanceChecker.Models;

namespace SystemPerformanceChecker.Core
{
    public sealed class ReaderManager(IPerformanceReader performanceReader, TargetChecker targetChecker, int interval = 1000) : IReaderManager
    {
        public event MetricHandler? MetricReceived;

        private readonly IPerformanceReader _performanceReader = performanceReader
            ?? throw new ArgumentNullException(nameof(performanceReader));

        public async Task StartMonitoringAsync(CancellationToken ct = default)
        {
            using PeriodicTimer timer = new PeriodicTimer(TimeSpan.FromMilliseconds(interval));

            while (await timer.WaitForNextTickAsync(ct))
            {
                PerformanceInfo currentPerformanceInfo = _performanceReader.GetPerformanceInfo();
                MetricReceived?.Invoke(in currentPerformanceInfo, in targetChecker);

            }
        }
    }
}
