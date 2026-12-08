using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Models;
using SystemPerformanceChecker.Core;
using System.IO;

namespace SystemPerformanceChecker.Core.Writers
{
    public sealed class ConsoleWriter
    {
        public void WriteToConsole(in PerformanceInfo info, in TargetChecker targetChecker)
        {

            Console.Write($"""

                {targetChecker.CategoryName} {targetChecker.InstanceName} - {targetChecker.CounterName}
                Date: {info.Time,2}, Total value: {WriterHelper.GetDisplayValue(targetChecker.CategoryName, info.PerformanceValue)}
                Top Process: {info.TopProcessName,2} - {WriterHelper.GetDisplayTopValue(targetChecker.ProcessCounterName, info.TopProcessValue)}

                """);

        }


    }
}
