# 💰ExpenseTracker — Django REST Framework

A Django REST Framework implementation of the ExpenseTracker personal finance tracking application.

## Overview

This project implements the shared ExpenseTracker business requirements using Django REST Framework and Django ORM.

It is one of four independent backend implementations in the [ExpenseTracker repository](../README.md).

## Technology Stack

- Python
- Django
- Django REST Framework
- Django ORM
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

Django REST Framework provides the API layer through serializers, views, and URL routing.

Django ORM handles database queries and persistence.

The implementation should keep request validation, business rules, and database operations organized and consistent with the shared API contract.

## Database Configuration

This implementation uses the PostgreSQL database:

`expense_drf_db`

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
3. Install the dependencies from `requirements.txt`.
4. Create and configure your `.env` file.
5. Apply Django migrations.
6. Run the development server.

```bash
python -m venv .venv
pip install -r requirements.txt
python manage.py check
python manage.py migrate
python manage.py runserver
```

Run Django management commands from the directory containing `manage.py`.

## API Documentation

Use the configured API endpoints and browsable API to explore the implementation.

The shared API behavior is documented in:

- [API Contract](../docs/api-contract.md)
- [Business Rules](../docs/business-rules.md)
- [Database Design](../docs/database-design.md)

## Related Implementations

- [ASP.NET Core Web API](../aspnetcore-api/README.md)
- [ASP.NET Core Minimal API](../minimal-api/README.md)
- [FastAPI](../fastapi/README.md)

[Back to main repository](../README.md)