using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemPerformanceChecker.Core.Abstractions
{
    public interface ISystemCategory
    {
        string[] GetInstanceNames(string categoryType);

    }
}
