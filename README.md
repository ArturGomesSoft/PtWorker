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
- xUnit (if tests are added)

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
23:00,5374.945
00:00,4129.104
01:00,6810.220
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
├── Models
├── Services
├── Settings
├── Libraries
│   └── PowerService.dll
│
├── Output
├── logs
│
├── Program.cs
├── Worker.cs
└── appsettings.json
```

## Assumptions

- The provided PowerService.dll is available in the Libraries folder.
- Trade volumes are aggregated by period.
- Generated files use local trading period times as defined by the challenge specifications.

## Notes

This solution was implemented as a .NET Worker Service and follows Dependency Injection and separation of concerns principles to keep business logic, data retrieval and file generation responsibilities isolated.
