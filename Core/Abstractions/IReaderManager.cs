using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Models;

namespace SystemPerformanceChecker.Core.Abstractions
{
    public interface IReaderManager
    {
        event MetricHandler? MetricReceived;
        Task StartMonitoringAsync(CancellationToken ct = default);

    }
}
