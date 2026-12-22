using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Strawhenge.Common.Logging;
using Strawhenge.Common.Unity.Logging;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Strawhenge.Common.Unity.Tests.Logging
{
    public class UnityLoggersTests
    {
        RecordingLogHandler _logHandler;
        ILogHandler _originalLogHandler;
        GameObject _context;
        LogLevel _logLevel;

        [SetUp]
        public void SetUp()
        {
            _logHandler = new RecordingLogHandler();
            _originalLogHandler = Debug.unityLogger.logHandler;
            Debug.unityLogger.logHandler = _logHandler;

            _context = new GameObject("Player");
            _logLevel = LogLevel.All;
        }

        [TearDown]
        public void TearDown()
        {
            Debug.unityLogger.logHandler = _originalLogHandler;
            Object.DestroyImmediate(_context);
        }

        [Test]
        public void CategorizedUnityLogger_should_log_categorized_messages_with_context()
        {
            var logger = new CategorizedUnityLogger(_context, () => _logLevel);

            logger.LogInformation("Information");
            logger.LogWarning("Warning");
            logger.LogError("Error");

            CollectionAssert.AreEqual(
                new[] { (LogType.Log, "Information"), (LogType.Warning, "Warning"), (LogType.Error, "Error") },
                _logHandler.Messages.Select(x => (x.LogType, x.Text)).ToArray());
            Assert.IsTrue(_logHandler.Messages.All(x => x.IsCategorized));
            Assert.IsTrue(_logHandler.Messages.All(x => ReferenceEquals(x.Context, _context)));
        }

        [Test]
        public void CategorizedUnityLogger_should_drop_messages_below_its_log_level()
        {
            _logLevel = LogLevel.Error;
            var logger = new CategorizedUnityLogger(_context, () => _logLevel);

            logger.LogInformation("Information");
            logger.LogWarning("Warning");
            logger.LogError("Error");
            logger.LogException(new Exception("Exception"));

            CollectionAssert.AreEqual(
                new[] { "Error" },
                _logHandler.Messages.Select(x => x.Text).ToArray());
            Assert.AreEqual(1, _logHandler.Exceptions.Count);
        }

        [Test]
        public void CategorizedUnityLogger_should_drop_exceptions_when_errors_are_off()
        {
            _logLevel = LogLevel.Information | LogLevel.Warning;
            var logger = new CategorizedUnityLogger(_context, () => _logLevel);

            logger.LogException(new Exception("Exception"));

            Assert.AreEqual(0, _logHandler.Exceptions.Count);
        }

        [Test]
        public void CategorizedUnityLogger_should_report_its_log_level()
        {
            _logLevel = LogLevel.Warning;
            var logger = new CategorizedUnityLogger(_context, () => _logLevel);

            Assert.IsTrue(logger.IsEnabled(LogLevel.Warning));
            Assert.IsFalse(logger.IsEnabled(LogLevel.Information));
            Assert.IsFalse(logger.IsEnabled(LogLevel.Error));
        }

        [Test]
        public void CategorizedUnityLogger_should_mark_exceptions_as_categorized()
        {
            var logger = new CategorizedUnityLogger(_context, () => _logLevel);

            logger.LogException(new Exception("Exception"));

            Assert.IsTrue(_logHandler.Exceptions.Single().IsCategorized);
        }

        [Test]
        public void UnityLogger_should_log_uncategorized_messages_with_context()
        {
            var logger = new UnityLogger(_context);

            logger.LogWarning("Warning");
            logger.LogException(new Exception("Exception"));

            var message = _logHandler.Messages.Single();
            Assert.AreEqual(LogType.Warning, message.LogType);
            Assert.AreEqual("Warning", message.Text);
            Assert.AreSame(_context, message.Context);
            Assert.IsFalse(message.IsCategorized);
            Assert.IsFalse(_logHandler.Exceptions.Single().IsCategorized);
        }

        [Test]
        public void LoggerScript_without_settings_should_log_uncategorized_messages()
        {
            var loggerScript = _context.AddComponent<LoggerScript>();

            loggerScript.Logger.LogWarning("Warning");

            Assert.IsFalse(_logHandler.Messages.Single().IsCategorized);
        }

        class RecordingLogHandler : ILogHandler
        {
            public List<(LogType LogType, Object Context, string Text, bool IsCategorized)> Messages { get; } =
                new List<(LogType, Object, string, bool)>();

            public List<(Exception Exception, bool IsCategorized)> Exceptions { get; } =
                new List<(Exception, bool)>();

            public void LogFormat(LogType logType, Object context, string format, params object[] args) =>
                Messages.Add((logType, context, string.Format(format, args), CategorizedLog.IsActive));

            public void LogException(Exception exception, Object context) =>
                Exceptions.Add((exception, CategorizedLog.IsActive));
        }
    }
}
