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
    public class StrawhengeLogHandlerTests
    {
        FakeLogHandler _innerHandler;
        StrawhengeLogHandler _handler;
        GameObject _context;
        bool _isMainThread;
        LogLevel _uncategorizedLogLevel;

        [SetUp]
        public void SetUp()
        {
            _innerHandler = new FakeLogHandler();
            _context = new GameObject("Player");
            _isMainThread = true;
            _uncategorizedLogLevel = LogLevel.All;

            _handler = CreateHandler(addPrefixes: true);
        }

        StrawhengeLogHandler CreateHandler(bool addPrefixes) =>
            new StrawhengeLogHandler(_innerHandler, () => _isMainThread, () => _uncategorizedLogLevel, addPrefixes);

        [TearDown]
        public void TearDown()
        {
            if (_context != null)
                Object.DestroyImmediate(_context);
        }

        [TestCase(LogType.Log, "Information")]
        [TestCase(LogType.Warning, "Warning")]
        [TestCase(LogType.Error, "Error")]
        [TestCase(LogType.Assert, "Assert")]
        public void Should_prefix_message_with_context_and_type(LogType logType, string label)
        {
            _handler.LogFormat(logType, _context, "{0}", "Did something.");

            var message = _innerHandler.Messages.Single();
            Assert.AreEqual(logType, message.LogType);
            Assert.AreSame(_context, message.Context);
            Assert.AreEqual($"[Player ({_context.GetInstanceID()})][{label}] Did something.", message.Text);
        }

        [Test]
        public void Should_prefix_message_with_type_only_when_there_is_no_context()
        {
            _handler.LogFormat(LogType.Warning, null, "{0}", "Did something.");

            Assert.AreEqual("[Warning] Did something.", _innerHandler.Messages.Single().Text);
        }

        [Test]
        public void Should_leave_out_destroyed_context()
        {
            var context = _context;
            Object.DestroyImmediate(_context);

            _handler.LogFormat(LogType.Log, context, "{0}", "Did something.");

            Assert.AreEqual("[Information] Did something.", _innerHandler.Messages.Single().Text);
        }

        [Test]
        public void Should_leave_out_context_when_not_on_main_thread()
        {
            _isMainThread = false;

            _handler.LogFormat(LogType.Log, _context, "{0}", "Did something.");

            Assert.AreEqual("[Information] Did something.", _innerHandler.Messages.Single().Text);
        }

        [Test]
        public void Should_format_arguments()
        {
            _handler.LogFormat(LogType.Log, null, "{0} has {1} items.", "Player", 3);

            Assert.AreEqual("[Information] Player has 3 items.", _innerHandler.Messages.Single().Text);
        }

        [Test]
        public void Should_keep_format_when_arguments_do_not_match()
        {
            _handler.LogFormat(LogType.Log, null, "Missing {1}", "Player");

            Assert.AreEqual("[Information] Missing {1}", _innerHandler.Messages.Single().Text);
        }

        [Test]
        public void Should_not_prefix_messages_when_prefixes_are_off()
        {
            _handler = CreateHandler(addPrefixes: false);

            _handler.LogFormat(LogType.Warning, _context, "{0} has {1} items.", "Player", 3);

            Assert.AreEqual("Player has 3 items.", _innerHandler.Messages.Single().Text);
        }

        [Test]
        public void Should_give_no_exception_prefix_when_prefixes_are_off()
        {
            _handler = CreateHandler(addPrefixes: false);

            _handler.LogException(new Exception("Failed."), _context);

            Assert.AreEqual(string.Empty, _innerHandler.Exceptions.Single().ForwardedPrefix);
        }

        [Test]
        public void Should_drop_uncategorized_messages_when_prefixes_are_off()
        {
            _handler = CreateHandler(addPrefixes: false);
            _uncategorizedLogLevel = LogLevel.Error;

            _handler.LogFormat(LogType.Warning, null, "{0}", "Warning");
            _handler.LogFormat(LogType.Error, null, "{0}", "Error");

            Assert.AreEqual("Error", _innerHandler.Messages.Single().Text);
        }

        [Test]
        public void Should_drop_uncategorized_messages_below_uncategorized_log_level()
        {
            _uncategorizedLogLevel = LogLevel.Error;

            _handler.LogFormat(LogType.Log, null, "{0}", "Information");
            _handler.LogFormat(LogType.Warning, null, "{0}", "Warning");
            _handler.LogFormat(LogType.Error, null, "{0}", "Error");
            _handler.LogFormat(LogType.Assert, null, "{0}", "Assert");

            CollectionAssert.AreEqual(
                new[] { "[Error] Error", "[Assert] Assert" },
                _innerHandler.Messages.Select(x => x.Text).ToArray());
        }

        [Test]
        public void Should_not_drop_categorized_messages()
        {
            _uncategorizedLogLevel = LogLevel.None;

            CategorizedLog.Invoke(() => _handler.LogFormat(LogType.Log, null, "{0}", "Information"));

            Assert.AreEqual("[Information] Information", _innerHandler.Messages.Single().Text);
        }

        [Test]
        public void Should_never_drop_exceptions()
        {
            _uncategorizedLogLevel = LogLevel.None;
            var exception = new Exception("Failed.");

            _handler.LogException(exception, _context);

            var logged = _innerHandler.Exceptions.Single();
            Assert.AreSame(exception, logged.Exception);
            Assert.AreSame(_context, logged.Context);
        }

        [Test]
        public void Should_mark_messages_as_forwarding_while_passed_to_inner_handler()
        {
            _handler.LogFormat(LogType.Log, null, "{0}", "Did something.");

            var message = _innerHandler.Messages.Single();
            Assert.IsTrue(message.WasForwarding);
            Assert.AreEqual(string.Empty, message.ForwardedPrefix);
            Assert.IsFalse(StrawhengeLogHandler.IsForwarding);
        }

        [Test]
        public void Should_give_exception_prefix_while_passed_to_inner_handler()
        {
            _handler.LogException(new Exception("Failed."), _context);

            var logged = _innerHandler.Exceptions.Single();
            Assert.IsTrue(logged.WasForwarding);
            Assert.AreEqual($"[Player ({_context.GetInstanceID()})][Exception] ", logged.ForwardedPrefix);
            Assert.IsFalse(StrawhengeLogHandler.IsForwarding);
            Assert.AreEqual(string.Empty, StrawhengeLogHandler.ForwardedPrefix);
        }

        class FakeLogHandler : ILogHandler
        {
            public List<LoggedMessage> Messages { get; } = new List<LoggedMessage>();

            public List<LoggedException> Exceptions { get; } = new List<LoggedException>();

            public void LogFormat(LogType logType, Object context, string format, params object[] args) =>
                Messages.Add(new LoggedMessage(
                    logType,
                    context,
                    string.Format(format, args),
                    StrawhengeLogHandler.IsForwarding,
                    StrawhengeLogHandler.ForwardedPrefix));

            public void LogException(Exception exception, Object context) =>
                Exceptions.Add(new LoggedException(
                    exception,
                    context,
                    StrawhengeLogHandler.IsForwarding,
                    StrawhengeLogHandler.ForwardedPrefix));
        }

        class LoggedMessage
        {
            public LoggedMessage(LogType logType, Object context, string text, bool wasForwarding, string forwardedPrefix)
            {
                LogType = logType;
                Context = context;
                Text = text;
                WasForwarding = wasForwarding;
                ForwardedPrefix = forwardedPrefix;
            }

            public LogType LogType { get; }

            public Object Context { get; }

            public string Text { get; }

            public bool WasForwarding { get; }

            public string ForwardedPrefix { get; }
        }

        class LoggedException
        {
            public LoggedException(Exception exception, Object context, bool wasForwarding, string forwardedPrefix)
            {
                Exception = exception;
                Context = context;
                WasForwarding = wasForwarding;
                ForwardedPrefix = forwardedPrefix;
            }

            public Exception Exception { get; }

            public Object Context { get; }

            public bool WasForwarding { get; }

            public string ForwardedPrefix { get; }
        }
    }
}
