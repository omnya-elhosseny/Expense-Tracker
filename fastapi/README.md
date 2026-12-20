# 💰ExpenseTracker — FastAPI

A FastAPI implementation of the ExpenseTracker personal finance tracking application using SQLAlchemy and Pydantic.

## Overview

This project implements the shared ExpenseTracker business requirements using FastAPI for API development, SQLAlchemy for database access, and Pydantic for data validation.

It is one of four independent backend implementations in the [ExpenseTracker repository](../README.md).

## Technology Stack

- Python
- FastAPI
- SQLAlchemy 2.0
- Pydantic
- Alembic
- PostgreSQL
- psycopg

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

FastAPI provides the HTTP API through route handlers and dependency injection.

Pydantic handles request and response data validation and serialization.

SQLAlchemy provides database access and ORM functionality, while Alembic manages database schema migrations.

## Database Configuration

This implementation uses the PostgreSQL database:

`expense_fastapi_db`

Database settings are loaded from environment variables through the local `.env` configuration.

Create your local `.env` file based on `.env.example`.

Do not commit `.env` or database credentials to source control.

## Getting Started

### Prerequisites

- Python
- pip
- PostgreSQL
- Docker Engine and Docker Compose (if using the repository's PostgreSQL setup)

### Setup

1. Start PostgreSQL using the instructions in the repository's [PostgreSQL setup](../infra/postgres/).
2. Create and activate a Python virtual environment.
3. Install the dependencies.
4. Create and configure your `.env` file.
5. Apply database migrations using Alembic.
6. Start the FastAPI development server.

```bash
python -m venv .venv
pip install -r requirements.txt
alembic upgrade head
uvicorn app.main:app --reload
```

Run these commands from the directory containing the relevant configuration files. Adjust the Uvicorn import path if the application entry point changes.

## API Documentation

FastAPI provides interactive API documentation while the application is running:

- Swagger UI: `/docs`
- ReDoc: `/redoc`

## Shared Documentation

- [API Contract](../docs/api-contract.md)
- [Business Rules](../docs/business-rules.md)
- [Database Design](../docs/database-design.md)

## Related Implementations

- [ASP.NET Core Web API](../aspnetcore-api/README.md)
- [ASP.NET Core Minimal API](../minimal-api/README.md)
- [Django REST Framework](../drf/README.md)

[Back to main repository](../README.md)