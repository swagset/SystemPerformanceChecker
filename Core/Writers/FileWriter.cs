using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemPerformanceChecker.Models;

namespace SystemPerformanceChecker.Core.Writers
{
    public sealed class FileWriter : IDisposable
    {
        private bool _isDisposed = false;

        private readonly FileStream _fileStream;
        private readonly StreamWriter _streamWriter;

        private readonly int bufferSize;

        public FileWriter(string fileName, int interval)
        {
            bufferSize = Math.Clamp(150*(5/interval), 150, 8192);



            _fileStream = new FileStream(
                path: $"{fileName} metrics.log",
                mode: FileMode.Append,
                access: FileAccess.Write,
                share: FileShare.Read,
                bufferSize: bufferSize,
                useAsync: false
                );

            _streamWriter = new StreamWriter(_fileStream, Encoding.UTF8, bufferSize: bufferSize);

        }

        public void WriteToFile(in PerformanceInfo info, in TargetChecker targetChecker)
        {
            ObjectDisposedException.ThrowIf(_isDisposed, this);

            _streamWriter.Write($"""

                {targetChecker.CategoryName} {targetChecker.InstanceName} - {targetChecker.CounterName}
                Date: {info.Time,2}, Total value: {WriterHelper.GetDisplayValue(targetChecker.CategoryName, info.PerformanceValue)}
                Top Process: {info.TopProcessName,2} - {WriterHelper.GetDisplayTopValue(targetChecker.ProcessCounterName, info.TopProcessValue)}

                """);
        }

        public void Dispose()
        {
            if (_isDisposed) return;

            _isDisposed = true;
            _streamWriter.Dispose();
            _fileStream.Dispose();

        }
    }
}
