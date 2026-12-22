using System;
using System.Collections.Generic;
using NUnit.Framework;
using Strawhenge.Common.Logging;

namespace Strawhenge.Common.Unity.Editor.Tests
{
    /// <summary>
    /// Writes log messages to the current test's output instead of the Console, and keeps them for assertions.
    /// </summary>
    class TestOutputLogger : ILogger
    {
        readonly List<string> _messages = new List<string>();

        public IReadOnlyList<string> Messages => _messages;

        public bool IsEnabled(LogLevel level) => true;

        public void LogInformation(string message) => Write($"[Information] {message}");

        public void LogWarning(string message) => Write($"[Warning] {message}");

        public void LogError(string message) => Write($"[Error] {message}");

        public void LogException(Exception exception) => Write($"[Exception] {exception}");

        void Write(string message)
        {
            _messages.Add(message);
            TestContext.WriteLine(message);
        }
    }
}
