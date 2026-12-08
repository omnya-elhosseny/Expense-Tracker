# 💰 ExpenseTracker — Backend Framework Comparison

A personal finance management REST API implemented using four different backend approaches:

1. ASP.NET Core Web API (Controllers)
2. ASP.NET Core Minimal API
3. Django REST Framework (DRF)
4. FastAPI

The goal is to build the same application four times while keeping the business requirements and API contracts consistent, then compare how each framework handles backend development.

## 🎯 Project Goals

This project is designed to explore and compare:

- Controller-based APIs vs endpoint-based APIs.
- ASP.NET Core Web API vs Minimal API.
- Django REST Framework vs FastAPI.
- ORM tools and database integration.
- Dependency Injection and application architecture.
- Data validation and serialization.
- Database migrations.
- API documentation.
- Automated testing.
- Developer experience and code organization.

## 🛠️ Technology Stacks

| Implementation | Framework | ORM | Validation | Database |
|---|---|---|---|---|
| ASP.NET Core API | ASP.NET Core Web API | Entity Framework Core | Data Annotations / FluentValidation | PostgreSQL |
| Minimal API | ASP.NET Core Minimal API | Entity Framework Core | Data Annotations / FluentValidation | PostgreSQL |
| DRF | Django REST Framework | Django ORM | DRF Serializers | PostgreSQL |
| FastAPI | FastAPI | SQLAlchemy 2.0 | Pydantic | PostgreSQL |

All four implementations initially use PostgreSQL to keep the database technology consistent during framework comparisons.

SQL Server can be introduced later as an additional database comparison.

## 📁 Repository Structure

```text
ExpenseTracker/
│
├── aspnetcore-api/
│   ├── ExpenseTracker.Api/
│   │   ├── Controllers/
│   │   ├── Models/
│   │   ├── DTOs/
│   │   ├── Services/
│   │   ├── Data/
│   │   └── Program.cs
│   ├── tests/
│   └── README.md
│
├── minimal-api/
│   ├── ExpenseTracker.Api/
│   │   ├── Endpoints/
│   │   ├── Models/
│   │   ├── DTOs/
│   │   ├── Services/
│   │   ├── Data/
│   │   └── Program.cs
│   ├── tests/
│   └── README.md
│
├── drf/
│   ├── config/
│   ├── categories/
│   ├── transactions/
│   ├── tests/
│   ├── manage.py
│   ├── requirements.txt
│   └── README.md
│
├── fastapi/
│   ├── app/
│   │   ├── routers/
│   │   ├── models/
│   │   ├── schemas/
│   │   ├── services/
│   │   ├── database.py
│   │   └── main.py
│   ├── tests/
│   ├── requirements.txt
│   └── README.md
│
├── infra/
│   ├── docker-compose.yml
│   └── .env.example
│
├── docs/
│   ├── database-design.md
│   ├── api-contract.md
│   ├── business-rules.md
│   └── comparison.md
│
├── .gitignore
└── README.md
```

## 📊 Application Overview

ExpenseTracker is a personal finance management application that allows users to manage income, expenses, categories, and financial summaries.

The four implementations must provide the same core functionality.

### Main Entities

#### Categories

| Column | Type | Description |
|---|---|---|
| Id | INT | Primary Key |
| Name | VARCHAR(100) | Category Name |
| Type | VARCHAR(10) | Income or Expense |
| CreatedAt | TIMESTAMP | Creation Date |

#### Transactions

| Column | Type | Description |
|---|---|---|
| Id | BIGINT | Primary Key |
| Title | VARCHAR(150) | Transaction Title |
| Description | VARCHAR(500) | Optional Description |
| Amount | DECIMAL(18,2) | Transaction Amount |
| CategoryId | INT | Foreign Key |
| TransactionDate | DATE | Transaction Date |
| CreatedAt | TIMESTAMP | Creation Date |

### Relationships

- One Category can have many Transactions.
- Each Transaction belongs to exactly one Category.
- A Category cannot be deleted while it has associated Transactions.
- Transaction amounts must be greater than zero.
- A Category has one type: Income or Expense.
- A Category's type cannot be changed while it has associated Transactions.

## 📏 Business Rules

All four implementations must follow the same rules:

1. Every transaction must have a title.
2. Amount must be greater than zero.
3. A transaction must belong to an existing category.
4. A category type must be either `Income` or `Expense`.
5. Category names must be unique within the same type.
6. Categories with associated transactions cannot be deleted.
7. The transaction type is determined by its category type.
8. Financial calculations must use decimal values, not floating-point values.

### Financial Summary

The application calculates:

- Total Income
- Total Expenses
- Balance

```text
Balance = Total Income - Total Expenses
```

## 🔌 API Contract

All implementations should expose equivalent REST endpoints.

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/categories` | Get all categories |
| GET | `/api/categories/{id}` | Get category by ID |
| POST | `/api/categories` | Create category |
| PUT | `/api/categories/{id}` | Update category |
| DELETE | `/api/categories/{id}` | Delete category |
| GET | `/api/transactions` | Get all transactions |
| GET | `/api/transactions/{id}` | Get transaction by ID |
| POST | `/api/transactions` | Create transaction |
| PUT | `/api/transactions/{id}` | Update transaction |
| DELETE | `/api/transactions/{id}` | Delete transaction |
| GET | `/api/transactions/summary` | Get financial summary |

Additional features:

- Filter transactions by category.
- Filter transactions by date range.
- Pagination.
- Sorting.

The exact request and response formats will be documented in `docs/api-contract.md`.

## 🐳 Database Setup

A shared PostgreSQL database is used for the initial framework comparison.

### Requirements

- Docker Desktop
- Git
- .NET SDK
- Python

### Start PostgreSQL

Navigate to the infrastructure directory:

```bash
cd infra
```

Create a `.env` file based on `.env.example`:

```env
POSTGRES_DB=expense_tracker_db
POSTGRES_USER=expense_user
POSTGRES_PASSWORD=your_strong_password
```

Start the database:

```bash
docker compose up -d
```

PostgreSQL connection details:

```text
Host: localhost
Port: 5432
Database: expense_tracker_db
Username: expense_user
Password: Your configured password
```

Check the running container:

```bash
docker ps
```

Each implementation will use its own database schema or isolated database configuration to prevent conflicts during development and testing.

## 🧪 Testing Strategy

The four implementations should be tested against equivalent scenarios.

Examples:

- Create a valid category.
- Reject a category with an invalid type.
- Create a transaction with a valid category.
- Reject a transaction with a negative amount.
- Reject a transaction with a non-existing category.
- Prevent deleting a category that has transactions.
- Filter transactions by date range.
- Calculate income, expenses, and balance correctly.

The same test cases should be applied to all four implementations.

## 📚 Framework Comparison

The comparison will focus on:

| Area | What to Compare |
|---|---|
| Project Structure | How each framework organizes applications |
| Routing | Controllers, Minimal API handlers, ViewSets, and APIRouters |
| Validation | Data Annotations, FluentValidation, Serializers, and Pydantic |
| ORM | EF Core, Django ORM, and SQLAlchemy |
| Dependency Injection | Built-in DI and framework-specific dependency patterns |
| CRUD | Amount of code required to implement CRUD |
| Migrations | EF Core Migrations, Django Migrations, and Alembic |
| Error Handling | Validation errors and custom exception handling |
| Documentation | Swagger / OpenAPI support |
| Testing | Unit and integration testing approaches |
| Performance | Response time and resource usage under equivalent conditions |
| Developer Experience | Simplicity, maintainability, and productivity |

## 🗺️ Development Roadmap

- [ ] Define shared business requirements.
- [ ] Design the database schema.
- [ ] Define the API contract.
- [ ] Configure shared PostgreSQL using Docker.
- [ ] Implement Categories CRUD in all four frameworks.
- [ ] Implement Transactions CRUD in all four frameworks.
- [ ] Add filtering and pagination.
- [ ] Implement financial summary.
- [ ] Add validation and error handling.
- [ ] Add automated tests.
- [ ] Compare the four implementations.
- [ ] Document findings in `docs/comparison.md`.
- [ ] Optionally compare SQL Server and PostgreSQL.

## 🎓 Learning Outcome

By completing this project, I aim to gain practical experience with four different API development approaches and understand their architectural differences, strengths, trade-offs, and development workflows.

**Project Type:** Backend / REST API / Framework Comparison

**Status:** 🚧 In Development