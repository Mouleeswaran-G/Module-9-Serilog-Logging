# Module 9 – Logging
## Audit & Error Logging for Student API

### Requirements
- .NET 10 SDK
- NuGet access for package restore

### Run
```bash
dotnet run --project StudentApiLogging
```

The API writes structured logs to the console and to a daily rolling file under `logs/` (`student-api-yyyyMMdd.txt`).

### Endpoints
- `GET /api/students` – list students
- `GET /api/students/{id}` – look up a student; logs success or a warning when not found
- `GET /api/students/test-error` – intentionally throws an exception to demonstrate error logging

### Packages
- Serilog.AspNetCore
- Serilog.Sinks.Console
- Serilog.Sinks.File

The application uses `ILogger<StudentsController>` as required. The test-error route is included only to demonstrate the unexpected-exception logging requirement; remove it if not needed in a real application.
