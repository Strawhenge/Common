using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FunctionalUtilities;
using Strawhenge.Common.Logging.Files;
using Xunit;

namespace Strawhenge.Common.Tests.Logging.Files
{
    public class LogFileWriterTests
    {
        static readonly DateTime Time = new DateTime(2026, 12, 22, 14, 6, 1, 23);
        const string Timestamp = "[2026-12-22 14:06:01.023] ";

        readonly StringWriter _output = new StringWriter();
        readonly LogFileWriter _writer;

        public LogFileWriterTests()
        {
            _writer = new LogFileWriter(_output, () => Time);
        }

        [Fact]
        public void Should_write_message_with_timestamp()
        {
            _writer.Write("[Player (123)][Information] Did something.");

            Assert.Equal(
                new[] { Timestamp + "[Player (123)][Information] Did something." },
                OutputLines());
        }

        [Fact]
        public void Should_write_stack_trace_indented_below_message()
        {
            _writer.Write("Something failed.", "Player.Update ()\nInventory.Add (Item item)\n");

            Assert.Equal(
                new[]
                {
                    Timestamp + "Something failed.",
                    "    Player.Update ()",
                    "    Inventory.Add (Item item)"
                },
                OutputLines());
        }

        [Fact]
        public void Should_not_write_empty_stack_trace()
        {
            _writer.Write("Message", "  ");

            Assert.Single(OutputLines());
        }

        [Fact]
        public void Should_flush_after_each_message()
        {
            var output = new FlushCountingWriter();
            var writer = new LogFileWriter(output, () => Time);

            writer.Write("One");
            writer.Write("Two", "Stack");

            Assert.Equal(2, output.FlushCount);
        }

        [Fact]
        public void Should_stop_writing_and_record_fault_when_output_fails()
        {
            var output = new FailingWriter();
            var writer = new LogFileWriter(output, () => Time);

            writer.Write("First");
            writer.Write("Second");

            Assert.True(writer.Fault.HasSome(out var fault));
            Assert.IsType<IOException>(fault);
            Assert.Equal(1, output.WriteAttempts);
        }

        [Fact]
        public void Should_ignore_writes_after_dispose()
        {
            _writer.Dispose();
            _writer.Write("Message");

            Assert.False(_writer.Fault.HasSome());
        }

        [Fact]
        public void Should_keep_each_message_whole_when_written_from_several_threads()
        {
            const int count = 2000;

            Parallel.For(0, count, i => _writer.Write($"Message {i}", $"Frame {i}"));

            var lines = OutputLines();
            Assert.Equal(count * 2, lines.Length);

            for (var i = 0; i < lines.Length; i += 2)
            {
                var number = lines[i].Substring((Timestamp + "Message ").Length);
                Assert.Equal("    Frame " + number, lines[i + 1]);
            }
        }

        [Fact]
        public void Should_write_to_file_that_can_be_read_while_open()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            try
            {
                using (var writer = LogFileWriter.Open(path, () => Time))
                {
                    writer.Write("Message");

                    string contents;
                    using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var reader = new StreamReader(stream))
                        contents = reader.ReadToEnd();

                    Assert.Equal(Timestamp + "Message" + Environment.NewLine, contents);
                }

                Assert.False(File.ReadAllBytes(path).Take(3).SequenceEqual(Encoding.UTF8.GetPreamble()));
            }
            finally
            {
                File.Delete(path);
            }
        }

        string[] OutputLines() =>
            _output.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

        class FlushCountingWriter : StringWriter
        {
            public int FlushCount { get; private set; }

            public override void Flush() => FlushCount++;
        }

        class FailingWriter : TextWriter
        {
            public int WriteAttempts { get; private set; }

            public override Encoding Encoding => Encoding.UTF8;

            public override void Write(char value)
            {
                WriteAttempts++;
                throw new IOException("Disk full.");
            }
        }
    }
}
