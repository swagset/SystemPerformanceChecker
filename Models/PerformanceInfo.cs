using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemPerformanceChecker.Models
{
    public readonly record struct PerformanceInfo(DateTime Time, float? PerformanceValue, string TopProcessName, float? TopProcessValue);

}
