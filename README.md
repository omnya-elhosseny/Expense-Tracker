# 💰 ExpenseTracker — Backend Framework Comparison

A personal finance tracking application for managing income and expenses through categories and transactions.

ExpenseTracker provides a way to record financial activity, organize transactions, and understand the current financial position through summary calculations.

## Project Overview

This repository contains four independent backend implementations of the same application:

1. **ASP.NET Core Web API** — Controller-based API using Entity Framework Core.
2. **ASP.NET Core Minimal API** — Minimal API endpoints using Entity Framework Core.
3. **Django REST Framework** — REST API using Django REST Framework and Django ORM.
4. **FastAPI** — REST API using FastAPI, SQLAlchemy, Pydantic, and Alembic.

The purpose is to implement the same business requirements and API contract using different backend frameworks, then compare their approaches to API development, database access, validation, architecture, and testing.

## Implementations

| Implementation | Technologies | Documentation |
|---|---|---|
| ASP.NET Core Web API | C#, ASP.NET Core, EF Core, PostgreSQL | [Read README](aspnetcore-api/README.md) |
| ASP.NET Core Minimal API | C#, ASP.NET Core Minimal API, EF Core, PostgreSQL | [Read README](minimal-api/README.md) |
| Django REST Framework | Python, Django, DRF, PostgreSQL | [Read README](drf/README.md) |
| FastAPI | Python, FastAPI, SQLAlchemy, Pydantic, Alembic, PostgreSQL | [Read README](fastapi/README.md) |

Each implementation has its own setup instructions and database. They are independent applications, but they follow the same agreed business rules and API contract.

## Core Features

- Create, retrieve, update, and delete categories.
- Create, retrieve, update, and delete financial transactions.
- Categorize transactions as income or expenses.
- Filter transactions by category and date range.
- Search transactions by title.
- Sort and paginate transaction results.
- Calculate total income, total expenses, and balance.
- Validate requests and return consistent API errors.

## Business Rules and API Documentation

The shared requirements are documented centrally:

- [Business Rules](docs/business-rules.md)
- [Database Design](docs/database-design.md)
- [API Contract](docs/api-contract.md)
- [Development Conventions](docs/development-conventions.md)

These documents define the expected behavior across all four implementations.

## Database

All implementations use PostgreSQL. Each one has a separate database to keep its data independent:

| Implementation | Database |
|---|---|
| ASP.NET Core Web API | `expense_aspnet_db` |
| ASP.NET Core Minimal API | `expense_minimal_db` |
| Django REST Framework | `expense_drf_db` |
| FastAPI | `expense_fastapi_db` |

PostgreSQL infrastructure is provided through Docker Compose.

See [PostgreSQL setup](infra/postgres/).

## Getting Started

1. Review the shared [Business Rules](docs/business-rules.md), [Database Design](docs/database-design.md), and [API Contract](docs/api-contract.md).
2. Set up the PostgreSQL database using the instructions in `infra/postgres/`.
3. Choose one of the four implementations.
4. Follow the setup and run instructions in that implementation's README.

You can run and explore each implementation independently.

## Project Scope

The current MVP focuses on categories, transactions, filtering, pagination, and financial summaries.

The following are outside the current MVP scope:

- Authentication and authorization.
- Multi-user support.
- Frontend application.
- Bank integration.
- Recurring transactions.
- Budgets and notifications.
- Multi-currency support.

## Project Structure

```text
ExpenseTracker/
├── aspnetcore-api/
├── minimal-api/
├── drf/
├── fastapi/
├── infra/
│   └── postgres/
├── docs/
├── BACKLOG.md
└── README.md
```

## Development Status

This repository is being developed incrementally. Refer to `BACKLOG.md` for planned work and implementation progress.
