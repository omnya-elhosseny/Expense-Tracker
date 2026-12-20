# 💰ExpenseTracker — ASP.NET Core Minimal API

A Minimal API implementation of the ExpenseTracker personal finance tracking application using ASP.NET Core and Entity Framework Core.

## Overview

This project implements the shared ExpenseTracker business requirements using ASP.NET Core Minimal API endpoints instead of the traditional Controller-based approach.

It is one of four independent backend implementations in the [ExpenseTracker repository](../README.md).

## Technology Stack

- C#
- ASP.NET Core Minimal API
- Entity Framework Core
- PostgreSQL
- Npgsql Entity Framework Core Provider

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

The application uses Minimal API route handlers to expose HTTP endpoints.

Entity Framework Core provides database access and persistence.

The implementation should keep endpoint definitions, business rules, and data access responsibilities organized without introducing unnecessary architectural complexity.

## Database Configuration

This implementation uses the PostgreSQL database:

`expense_minimal_db`

Configure the connection string through the application's configuration system.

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

When the application is running, use its configured OpenAPI documentation endpoint, if enabled, to explore the API.

The shared API behavior is documented in:

- [API Contract](../docs/api-contract.md)
- [Business Rules](../docs/business-rules.md)
- [Database Design](../docs/database-design.md)

## Related Implementations

- [ASP.NET Core Web API](../aspnetcore-api/README.md)
- [Django REST Framework](../drf/README.md)
- [FastAPI](../fastapi/README.md)

[Back to main repository](../README.md)