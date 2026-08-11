# LogAnalyzer

A small C# console tool that parses log files, summarizes entries by severity level (ERROR / WARN / INFO), and exports the results to CSV.

Built to get hands-on with C# and .NET after working primarily in Python and C/C++, and to explore patterns relevant to test/QA tooling (log parsing, defect-style categorization, structured output).

## What it does

- Reads a plain-text log file line by line
- Extracts entries containing `ERROR`, `WARN`, or `INFO`
- Prints a summary count of each level to the console, sorted by frequency
- Exports the full parsed entry list to a CSV file for further analysis

## Why it's structured this way

Parsing logic (`LogParser.cs`) is kept separate from the console entry point (`Program.cs`) and from file I/O concerns, so the core logic can be unit tested independently of the file system or console. This mirrors how I'd want to structure a larger tool — e.g. a defect-tracking or test-log analysis pipeline.

## Project structure

```
LogAnalyzer/
├── LogAnalyzer.sln
├── LogAnalyzer/              # console app
│   ├── Program.cs
│   ├── LogParser.cs
│   └── sample.log
├── LogAnalyzer.Tests/        # xUnit test project
│   └── LogParserTests.cs
└── README.md
```

## Running it

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
# Build and run against the included sample log
dotnet run --project LogAnalyzer -- LogAnalyzer/sample.log summary.csv

# Run the test suite
dotnet test
```

Example output:

```
Log Summary:
  ERROR: 3
  INFO: 2
  WARN: 2

Detailed results exported to summary.csv
```

## Possible extensions

- Support additional log formats (JSON, syslog)
- Add a `--filter` flag to only export a specific severity level
- Add timestamp parsing and time-bucketed summaries (e.g., errors per hour)
