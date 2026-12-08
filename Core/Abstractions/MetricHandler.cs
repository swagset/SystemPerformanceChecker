using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Models;

namespace SystemPerformanceChecker.Core.Abstractions
{
    public delegate void MetricHandler(in PerformanceInfo performanceInfo, in TargetChecker targetChecker);

}
