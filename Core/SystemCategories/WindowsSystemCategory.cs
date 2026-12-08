using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Core.Abstractions;

namespace SystemPerformanceChecker.Core.Catalogs
{
    internal class WindowsSystemCategory : ISystemCategory
    {


        public string[] GetInstanceNames(string categoryName){

            ArgumentException.ThrowIfNullOrWhiteSpace(categoryName);

            return new PerformanceCounterCategory(categoryName).GetInstanceNames();
        }


    }
}
