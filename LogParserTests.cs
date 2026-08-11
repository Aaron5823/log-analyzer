using System.Collections.Generic;
using Xunit;
using LogAnalyzer;

namespace LogAnalyzer.Tests
{
    public class LogParserTests
    {
        [Fact]
        public void Parse_IdentifiesErrorLevel()
        {
            var parser = new LogParser();
            var lines = new[] { "2026-08-10 ERROR Connection failed" };

            var result = parser.Parse(lines);

            Assert.Single(result);
            Assert.Equal("ERROR", result[0].Level);
        }

        [Fact]
        public void Parse_IgnoresLinesWithoutLogLevel()
        {
            var parser = new LogParser();
            var lines = new[] { "just some random text", "ERROR real error" };

            var result = parser.Parse(lines);

            Assert.Single(result);
        }

        [Fact]
        public void Summarize_CountsEntriesByLevel()
        {
            var parser = new LogParser();
            var entries = new List<LogEntry>
            {
                new LogEntry { Level = "ERROR", Message = "a" },
                new LogEntry { Level = "ERROR", Message = "b" },
                new LogEntry { Level = "INFO", Message = "c" }
            };

            var summary = parser.Summarize(entries);

            Assert.Equal(2, summary["ERROR"]);
            Assert.Equal(1, summary["INFO"]);
        }

        [Fact]
        public void Summarize_OrdersByFrequencyDescending()
        {
            var parser = new LogParser();
            var entries = new List<LogEntry>
            {
                new LogEntry { Level = "INFO", Message = "a" },
                new LogEntry { Level = "ERROR", Message = "b" },
                new LogEntry { Level = "ERROR", Message = "c" },
                new LogEntry { Level = "ERROR", Message = "d" }
            };

            var summary = parser.Summarize(entries);
            var firstKey = new List<string>(summary.Keys)[0];

            Assert.Equal("ERROR", firstKey);
        }

        [Fact]
        public void ExportToCsv_WritesHeaderAndRows()
        {
            var parser = new LogParser();
            var entries = new List<LogEntry>
            {
                new LogEntry { Level = "WARN", Message = "Low disk space" }
            };

            string tempFile = System.IO.Path.GetTempFileName();
            parser.ExportToCsv(entries, tempFile);
            string content = System.IO.File.ReadAllText(tempFile);
            System.IO.File.Delete(tempFile);

            Assert.Contains("Level,Message", content);
            Assert.Contains("WARN,\"Low disk space\"", content);
        }
    }
}
