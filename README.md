# PtWorker

PtWorker is a .NET 10 Worker Service that periodically retrieves power trades from the provided PowerService library, aggregates trade volumes by period and generates CSV output files containing the resulting power position.

Has been made to answer the Coding Challenge from AXSO TIM (axso_etrm_coding_challenge) received on **04/12/2026** from **Lauren David - Axpo Group**.
## Features

- Periodic execution using a configurable interval.
- Immediate execution when the application starts.
- Aggregation of trade volumes by period.
- CSV file generation.
- Configurable output folder.
- Structured logging using Serilog.
- Graceful shutdown support.

## Technology Stack

- .NET 10
- Worker Service
- Dependency Injection
- Options Pattern
- Serilog
- xUnit

## Configuration

Application settings are stored in `appsettings.json`.

Example:

```json
{
  "WorkerSettings": {
    "IntervalMinutes": 5,
    "OutputFolder": "Output"
  }
}
```

### Configuration Parameters

| Parameter | Description |
|------------|-------------|
| IntervalMinutes | Interval between extractions in minutes |
| OutputFolder | Folder where CSV files are generated |

## CSV Output

Generated files follow the naming convention:

```text
PowerPosition_YYYYMMDD_HHMM.csv
```

Example:

```text
PowerPosition_20261208_2157.csv
```

Output format:

```csv
Local Time,Volume
23:00,5374.94
00:00,4129.10
01:00,6810.22
```

## Running the Application

Build:

```bash
dotnet build
```

Run:

```bash
dotnet run
```

## Logging

Application logs are written to:

```text
logs/
```

Example log entries:

```text
Worker started
Retrieved 10 trades for trading date 2026-12-08
CSV generated: Output\PowerPosition_20261208_2157.csv
```

## Project Structure

```text
PtWorker
│
├── PtWorker
│   ├── Libraries
│   ├── Models
│   ├── Scheduling
│   ├── Services
│   ├── Settings
│   ├── Program.cs
│   ├── Worker.cs
│   └── appsettings.json
│
├── PtWorker.Tests
│   ├── Scheduling
│   └── Services
│
├── PtWorker.slnx
└── README.md
```

## Assumptions

- The provided PowerService.dll is available in the Libraries folder.
- Trade volumes are aggregated by period.
- Generated files use local trading period times as defined by the challenge specifications.

## Daylight Saving Time (DST) Considerations

The application uses the Europe/London time zone, as required by
the coding challenge specifications.

The trading date is determined using the Europe/London time zone,
rather than relying on the local time zone of the machine running
the application.

### Trading Periods

According to the specifications, the first trading period starts
at 23:00 on the previous calendar day.

The current implementation maps trading periods to local hours
assuming a standard 24-period trading day.

### DST Transitions

During Daylight Saving Time transitions, a calendar day in the
Europe/London time zone may contain 23 or 25 hours instead of 24.

The provided PowerService.dll is responsible for supplying the
trading periods, but its behavior during DST transitions has
not been explicitly documented or verified.

In particular, it is unclear whether the library returns:

- 23 periods when clocks move forward.
- 25 periods when clocks move backward.
- A fixed set of 24 periods using an internal trading convention.

### Current Implementation and Limitations

The application aggregates volumes using the period numbers
returned by PowerService.dll.

The conversion from period numbers to local hours currently
assumes a standard 24-period trading day.

Consequently, the correct representation of local hours during
DST transitions cannot be guaranteed without further information
about the library's behavior.

This limitation has been identified and documented deliberately,
rather than introducing any assumptions about the behavior of the
provided trading library, other than those that are documented.

## Scheduling

The application runs an extraction immediately at startup.

Subsequent extractions follow the configured interval.

The scheduler uses a monotonic clock to avoid timing
problems caused by system clock adjustments.

If an extraction takes longer than expected, delayed
scheduled executions are processed sequentially.

## Error Handling

The application handles extraction failures without
terminating the Worker.

Failed extractions are retried up to three times,
with a five-second delay between attempts.

If all attempts fail, the error is logged and the
Worker continues processing subsequent scheduled
extractions.

## Unit Tests

The solution includes unit tests using xUnit.

Tests cover:

- Power position aggregation.
- Positive and negative trade volumes.
- Empty trade collections.
- CSV file generation and formatting.
- CSV filename validation.
- Extraction scheduling calculations.

Run all tests using:

```bash
dotnet test
```

## Notes

This solution was implemented as a .NET Worker Service and follows Dependency Injection and separation of concerns principles to keep business logic, data retrieval and file generation responsibilities isolated.
