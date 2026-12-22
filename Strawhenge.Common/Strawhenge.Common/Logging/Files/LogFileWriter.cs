using System;
using System.Globalization;
using System.IO;
using System.Text;
using FunctionalUtilities;

namespace Strawhenge.Common.Logging.Files
{
    /// <summary>
    /// Writes timestamped log lines. Safe to call from several threads at once.
    /// Each message is flushed straight away, so the last lines before a crash are kept.
    /// Never throws while writing: after the first failure it stops and exposes the failure through <see cref="Fault"/>.
    /// </summary>
    public class LogFileWriter : IDisposable
    {
        const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";
        const string StackTraceIndent = "    ";

        /// <summary>
        /// Opens a file for writing, appending if it exists. Other programs can still read it while the game runs.
        /// </summary>
        public static LogFileWriter Open(string path, Func<DateTime> getTime = null)
        {
            var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            return new LogFileWriter(writer, getTime);
        }

        readonly object _lock = new object();
        readonly TextWriter _writer;
        readonly Func<DateTime> _getTime;

        volatile Exception _fault;
        bool _disposed;

        public LogFileWriter(TextWriter writer, Func<DateTime> getTime = null)
        {
            _writer = writer ?? throw new ArgumentNullException(nameof(writer));
            _getTime = getTime ?? (() => DateTime.Now);
        }

        /// <summary>
        /// The exception that stopped writing, or none while writing works.
        /// </summary>
        public Maybe<Exception> Fault
        {
            get
            {
                var fault = _fault;
                return fault == null ? Maybe.None<Exception>() : Maybe.Some(fault);
            }
        }

        /// <summary>
        /// Writes "[timestamp] message", followed by the stack trace indented on the lines below, if one is given.
        /// </summary>
        public void Write(string message, string stackTrace = null)
        {
            lock (_lock)
            {
                if (_disposed || _fault != null)
                    return;

                try
                {
                    _writer.Write('[');
                    _writer.Write(_getTime().ToString(TimestampFormat, CultureInfo.InvariantCulture));
                    _writer.Write("] ");
                    _writer.WriteLine(message);

                    if (!string.IsNullOrWhiteSpace(stackTrace))
                        WriteStackTrace(stackTrace);

                    _writer.Flush();
                }
                catch (Exception exception)
                {
                    _fault = exception;
                }
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                if (_disposed)
                    return;

                _disposed = true;

                try
                {
                    _writer.Dispose();
                }
                catch (Exception exception)
                {
                    if (_fault == null)
                        _fault = exception;
                }
            }
        }

        void WriteStackTrace(string stackTrace)
        {
            foreach (var line in stackTrace.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries))
            {
                _writer.Write(StackTraceIndent);
                _writer.WriteLine(line);
            }
        }
    }
}
