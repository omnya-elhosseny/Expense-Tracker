# 💰ExpenseTracker — ASP.NET Core Web API

A controller-based implementation of the ExpenseTracker personal finance tracking application using ASP.NET Core and Entity Framework Core.

## Overview

This project implements the shared ExpenseTracker business requirements through ASP.NET Core Web API Controllers.

It is one of 4 independent backend implementations in the [ExpenseTracker repository](../README.md).

## Technology Stack

- C#
- ASP.NET Core Web API
- ASP.NET Core Controllers
- Entity Framework Core
- PostgreSQL
- Npgsql Entity Framework Core Provider
- Swagger / OpenAPI

## Features

The implementation is intended to support:

- Category management (CRUD).
- Transaction management (CRUD).
- Transaction filtering by category and date range.
- Case-insensitive transaction title search.
- Sorting and pagination.
- Financial summary calculations.
- Request validation and consistent error responses.

## Architecture

The application uses ASP.NET Core Controllers to expose HTTP endpoints and Entity Framework Core for database access.

The implementation should keep responsibilities organized across API endpoints, application/business logic, and data access as the codebase evolves.

## Database Configuration

This implementation uses the PostgreSQL database:

`expense_aspnet_db`

Configure the connection string using the application's configuration system.

For local development, use `appsettings.Development.json`. Do not commit credentials or other secrets to source control.

## Getting Started

### Prerequisites

- .NET SDK 10
- PostgreSQL
- Docker Engine and Docker Compose (if using the repository's PostgreSQL setup)

### Setup

1. Start PostgreSQL using the instructions in the repository's [PostgreSQL setup](../infra/postgres/).
2. Configure the development connection string.
3. Restore the NuGet packages.
4. Apply the database migrations once they are available.
5. Run the ASP.NET Core project.

```bash
dotnet restore
dotnet build
dotnet run
```

Run these commands from the directory containing the relevant `.csproj` file.

## API Documentation

When the application is running, use its configured Swagger UI endpoint to explore the API.

The shared API behavior is documented in:

- [API Contract](../docs/api-contract.md)
- [Business Rules](../docs/business-rules.md)
- [Database Design](../docs/database-design.md)

## Related Implementations

- [ASP.NET Core Minimal API](../minimal-api/README.md)
- [Django REST Framework](../drf/README.md)
- [FastAPI](../fastapi/README.md)

[Back to main repository](../README.md)