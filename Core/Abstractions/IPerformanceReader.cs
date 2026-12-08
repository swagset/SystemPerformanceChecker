using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Models;

namespace SystemPerformanceChecker.Core.Abstractions
{
    public interface IPerformanceReader : IDisposable
    {
        PerformanceInfo GetPerformanceInfo();
        (string Name, float? Value) GetTopProcess();

    }
}
