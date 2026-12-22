# findings-tracker
[![CI](https://github.com/h-musial/findings-tracker/actions/workflows/ci.yml/badge.svg)](https://github.com/h-musial/findings-tracker/actions/workflows/ci.yml)

A web API for importing, triaging and tracking security findings, starting with reports from my scanner, [GoScan](https://github.com/h-musial/goscan).

Status: early development. The API stores findings in PostgreSQL and has automated tests. Authentication and an Angular frontend are planned.

## Tech stack

- C# and ASP.NET Core Web API on .NET 10
- Entity Framework Core with PostgreSQL
- Scalar for interactive API docs (development only)
- xUnit unit and integration tests
- GitHub Actions CI, CodeQL code scanning and Dependabot

## Run it locally

Requires the .NET 10 SDK and PostgreSQL.

Create a PostgreSQL user and database for the app, such as the user `findings_app` and the database `findings`. From the repository root, store the test connection string in the test project's user secrets:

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

## Run the tests

Create a separate test database (for example `findings_test`, owned by the same PostgreSQL user) and store its connection string in the test project's user secrets:

    cd tests/FindingsTracker.Api.Tests
    dotnet user-secrets init
    dotnet user-secrets set "ConnectionStrings:Test" "Host=localhost;Port=5432;Database=findings_test;Username=findings_app;Password=<your password>"

Then, from the repository root, with the API stopped:

    dotnet test

## Automated checks

Every pull request builds the project and runs the tests on GitHub Actions against a PostgreSQL service container. CodeQL scans the code, and Dependabot proposes dependency updates weekly.

## Known limitations

- There is no authentication yet, so anyone who can reach the API can read and change findings.
- The list endpoint returns every finding, with no paging yet.