using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemPerformanceChecker.Models
{
    public readonly record struct TargetChecker(string CategoryName, string CounterName, string InstanceName, string ProcessCounterName, int Interval, string DisplayName);

}
