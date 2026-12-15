# findings-tracker

A web API for importing, triaging and tracking security findings, starting with reports from my scanner, [GoScan](https://github.com/h-musial/goscan).

Status: early development. The API stores findings in PostgreSQL. Tests, authentication and an Angular frontend are planned.

## Tech stack

- C# and ASP.NET Core Web API on .NET 10
- Entity Framework Core with PostgreSQL
- Scalar for interactive API docs (development only)

## Run it locally

Requires the .NET 10 SDK and PostgreSQL.

Create a PostgreSQL user and database for the app, such as the user `findings_app` and the database `findings`. Then, from `src/FindingsTracker.Api`, store the connection string in user secrets:

    dotnet user-secrets init
    dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=findings;Username=findings_app;Password=<your password>"

Install the EF Core tool, create the tables, and start the API:

    dotnet tool install --global dotnet-ef --version 10.*
    dotnet ef database update
    dotnet run

Open the address printed in the terminal and add `/scalar/v1` to try the API.

## Endpoints

| Method | Path | Description |
| --- | --- | --- |
| GET | /api/findings | List all findings, newest first |
| GET | /api/findings/{id} | Get one finding, or 404 if it does not exist |
| POST | /api/findings | Create a finding (201 with a Location header) |
| PATCH | /api/findings/{id}/status | Change a finding's status (204) |

## Known limitations

- There is no authentication yet, so anyone who can reach the API can read and change findings.
- There are no automated tests yet.