# findings-tracker

A web API for importing, triaging and tracking security findings, starting with reports from my scanner, [GoScan](https://github.com/h-musial/goscan).

Status: early development. The core endpoints work with in-memory storage. A database, tests, authentication and an Angular frontend are planned.

## Tech stack

- C# and ASP.NET Core Web API on .NET 10
- Scalar for interactive API docs (development only)

## Run it locally

Requires the .NET 10 SDK.

```powershell
cd src/FindingsTracker.Api
dotnet run
```

Open the address printed in the terminal and add `/scalar/v1` to try the API.

## Endpoints

| Method | Path | Description |
| --- | --- | --- |
| GET | /api/findings | List all findings |
| GET | /api/findings/{id} | Get one finding, or 404 if it does not exist |
| POST | /api/findings | Create a finding (201 with a Location header) |

## Known limitations

- Findings are stored in memory and are lost when the app restarts.
- Input is not validated yet, and clients can set fields they should not (such as status). Both are planned fixes.