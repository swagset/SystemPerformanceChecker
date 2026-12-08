using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemPerformanceChecker.Core
{
    public sealed class WriterHelper
    {
        public static readonly string[] MemoryUnits = ["B", "KB", "MB", "GB", "TB"];

        public static string GetDisplayValue(string categoryName, float? value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(categoryName);

            if (value is null) return "N/A";

            if (categoryName == "Memory") return FormatBytes((float)value, 2);

            return $"{value:F2}%";

        }

        public static string GetDisplayTopValue(string counterName, float? value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(counterName);

            if (value is null) return "N/A";

            if (counterName.Contains('%')) return $"{value:F2}%";

            else if (counterName.Contains("/sec")) return FormatBytes((float)value) +"/s";

            return FormatBytes((float)value);


        }

        public static string FormatBytes(float value, int startUnitIndex = 0)
        {
            int unitIndex = startUnitIndex;
            float finalValue = value;

            if (value <= 0) return $"{finalValue:F2} {MemoryUnits[unitIndex]}";

            while (finalValue is < 1 or >= 1024)
            {
                if (finalValue < 1 && unitIndex > 0)
                {
                    finalValue *= 1024;
                    unitIndex -= 1;
                    continue;

                }

                else if (finalValue >= 1024 && unitIndex < MemoryUnits.Length - 1)
                {
                    finalValue /= 1024;
                    unitIndex += 1;
                    continue;
                }

                break;

            }

            return $"{finalValue:F2} {MemoryUnits[unitIndex]}";


        }


    }
}
