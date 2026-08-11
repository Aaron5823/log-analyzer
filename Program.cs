using System;
using System.IO;

namespace LogAnalyzer
{
    class Program
    {
        static void Main(string[] args)
        {
            string inputPath = args.Length > 0 ? args[0] : "sample.log";
            string outputPath = args.Length > 1 ? args[1] : "summary.csv";

            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"File not found: {inputPath}");
                return;
            }

            var lines = File.ReadAllLines(inputPath);
            var parser = new LogParser();

            var entries = parser.Parse(lines);
            var summary = parser.Summarize(entries);

            Console.WriteLine("Log Summary:");
            foreach (var kv in summary)
                Console.WriteLine($"  {kv.Key}: {kv.Value}");

            parser.ExportToCsv(entries, outputPath);
            Console.WriteLine($"\nDetailed results exported to {outputPath}");
        }
    }
}
