# ExpenseTracker ASP.NET Core API

Controller-based ExpenseTracker implementation using ASP.NET Core 10, EF Core, and PostgreSQL. This backend is independent of the other implementations in the [repository](../README.md); shared behavior is specified in [business rules](../docs/business-rules.md), [database design](../docs/database-design.md), and the [API contract](../docs/api-contract.md).

## Features and Architecture

The API provides category and transaction CRUD, transaction filtering/search/sorting/pagination, and financial summaries. Controllers bind and validate HTTP requests, services enforce business rules, and `ExpenseDbContext` persists categories and transactions. Transaction type comes from its category.

```mermaid
flowchart LR
    Client --> Controllers
    Controllers --> Services
    Services --> DbContext[EF Core ExpenseDbContext]
    DbContext --> PostgreSQL
    Services --> DTOs[Request and response DTOs]
```

The database stores transaction type through the required category relationship:

```mermaid
erDiagram
    CATEGORIES ||--o{ TRANSACTIONS : classifies
    CATEGORIES {
        int id PK
        string name
        enum type
    }
    TRANSACTIONS {
        int id PK
        int category_id FK
        string title
        string description
        decimal amount
        date transaction_date
    }
    SEED_HISTORY {
        string seed_key PK
    }
```

## Prerequisites

- .NET SDK 10
- Docker Compose, or a PostgreSQL instance reachable by the API
- The `dotnet-ef` tool version matching EF Core (10.0.15) for migrations

## Local Setup

From the repository root, create a local PostgreSQL environment file from the template, then edit it to use database `expense_aspnet_db` and a strong local password. The `.env` file is ignored by Git.

```bash
cp infra/postgres/.env.example infra/postgres/.env
docker compose -f infra/postgres/docker-compose.yml up -d
```

Set the API connection string in the same shell. Its password must match `POSTGRES_PASSWORD` in `infra/postgres/.env`:

```bash
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5433;Database=expense_aspnet_db;Username=expense_user;Password=YOUR_LOCAL_PASSWORD'
```

PowerShell equivalent:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Host=localhost;Port=5433;Database=expense_aspnet_db;Username=expense_user;Password=YOUR_LOCAL_PASSWORD'
```

The API project is in `ExpenseTracker.Api/`. Restore packages, install EF tooling if needed, apply migrations, and start the API:

```bash
cd aspnetcore-api/ExpenseTracker.Api
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef database update
dotnet run --launch-profile http
```

If `dotnet-ef` is already installed, skip the install command. The API does not apply migrations automatically. Once connected, it runs the idempotent initial-category seeder at startup.

## Configuration and Database

`ConnectionStrings__DefaultConnection` overrides `ConnectionStrings:DefaultConnection` from `appsettings.json`. Keep passwords in local environment variables or untracked configuration; never commit `.env` or credential-bearing settings files.

Migrations are stored in `ExpenseTracker.Api/Migrations/`. After changing the EF model, create and apply a migration from `aspnetcore-api/ExpenseTracker.Api`:

```bash
dotnet ef migrations add DescribeYourChange
dotnet ef database update
```

To roll back to a previous migration, pass its name to `dotnet ef database update <MigrationName>`. Do not edit an already-applied migration to change a database schema.

## Tests

Run the unit and HTTP integration tests from the repository root:

```bash
dotnet test aspnetcore-api/ExpenseTracker.Api.Tests/ExpenseTracker.Api.Tests.csproj
```

Tests use isolated SQLite in-memory databases and do not connect to the development PostgreSQL database.

## Swagger and API Examples

In Development, Swagger UI is available at `http://localhost:5263/swagger` when started with the `http` launch profile. OpenAPI JSON is at `/swagger/v1/swagger.json`.

Representative requests (replace the category ID with an existing ID):

```bash
curl -X POST http://localhost:5263/api/v1/categories \
  -H 'Content-Type: application/json' \
  -d '{"name":"Example Food","type":"Expense"}'

curl -X POST http://localhost:5263/api/v1/transactions \
  -H 'Content-Type: application/json' \
  -d '{"categoryId":1,"title":"Lunch","amount":150.00,"transactionDate":"2026-01-15"}'

curl 'http://localhost:5263/api/v1/transactions?startDate=2026-01-01&endDate=2026-01-31&search=lunch&sortBy=amount&sortDirection=DESC&page=1&pageSize=10'

curl 'http://localhost:5263/api/v1/summary?startDate=2026-01-01&endDate=2026-01-31'
```

Routes are `GET/POST /api/v1/categories`, `GET/PUT/DELETE /api/v1/categories/{id}`, `GET/POST /api/v1/transactions`, `GET/PUT/DELETE /api/v1/transactions/{id}`, and `GET /api/v1/summary`. Requests use camelCase JSON; dates use `YYYY-MM-DD`. Validation and resource errors use the shared error response format.

## Related Implementations

- [ASP.NET Core Minimal API](../minimal-api/README.md)
- [Django REST Framework](../drf/README.md)
- [FastAPI](../fastapi/README.md)
