using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LogAnalyzer
{
    public class LogEntry
    {
        public string Level { get; set; } = "";
        public string Message { get; set; } = "";
    }

    public class LogParser
    {
        private static readonly string[] Levels = { "ERROR", "WARN", "INFO" };

        /// <summary>
        /// Parses raw log lines into structured LogEntry objects.
        /// Lines without a recognized level are ignored.
        /// </summary>
        public List<LogEntry> Parse(string[] lines)
        {
            var entries = new List<LogEntry>();

            foreach (var line in lines)
            {
                var level = Levels.FirstOrDefault(l => line.Contains(l));
                if (level != null)
                {
                    entries.Add(new LogEntry
                    {
                        Level = level,
                        Message = line.Trim()
                    });
                }
            }

            return entries;
        }

        /// <summary>
        /// Groups entries by level and returns counts, sorted by frequency descending.
        /// </summary>
        public Dictionary<string, int> Summarize(List<LogEntry> entries)
        {
            return entries
                .GroupBy(e => e.Level)
                .OrderByDescending(g => g.Count())
                .ToDictionary(g => g.Key, g => g.Count());
        }

        /// <summary>
        /// Writes parsed entries out to a CSV file.
        /// </summary>
        public void ExportToCsv(List<LogEntry> entries, string outputPath)
        {
            using var writer = new StreamWriter(outputPath);
            writer.WriteLine("Level,Message");
            foreach (var entry in entries)
            {
                var escapedMessage = entry.Message.Replace("\"", "\"\"");
                writer.WriteLine($"{entry.Level},\"{escapedMessage}\"");
            }
        }
    }
}
