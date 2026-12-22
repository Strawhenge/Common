using System;
using System.Collections.Generic;
using Strawhenge.Common.Logging;

namespace Strawhenge.Common.Tests.Logging
{
    class FakeLogger : ILogger
    {
        readonly List<string> _information = new List<string>();
        readonly List<string> _warnings = new List<string>();
        readonly List<string> _errors = new List<string>();
        readonly List<Exception> _exceptions = new List<Exception>();

        public IReadOnlyList<string> Information => _information;

        public IReadOnlyList<string> Warnings => _warnings;

        public IReadOnlyList<string> Errors => _errors;

        public IReadOnlyList<Exception> Exceptions => _exceptions;

        public bool IsEnabled(LogLevel level) => true;

        public void LogInformation(string message) => _information.Add(message);

        public void LogWarning(string message) => _warnings.Add(message);

        public void LogError(string message) => _errors.Add(message);

        public void LogException(Exception exception) => _exceptions.Add(exception);
    }
}