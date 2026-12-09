# ExpenseTracker — Development Backlog

This backlog tracks all business requirements, development tasks, infrastructure work, and comparison activities for the four ExpenseTracker implementations.

## Task Status Legend

- [ ] Not Started
- [x] Completed

---

# EPIC 1 — Project Foundation

## 1.1 Repository Setup

- [ ] Create GitHub repository.
- [ ] Create root README.md.
- [ ] Create root .gitignore.
- [ ] Create BACKLOG.md.
- [ ] Create aspnetcore-api directory.
- [ ] Create minimal-api directory.
- [ ] Create drf directory.
- [ ] Create fastapi directory.
- [ ] Create infra directory.
- [ ] Create docs directory.
- [ ] Add README.md to each implementation.
- [ ] Define naming conventions.
- [ ] Define branch and commit conventions.

## 1.2 Shared Documentation

- [ ] Create docs/database-design.md.
- [ ] Create docs/business-rules.md.
- [ ] Create docs/api-contract.md.
- [ ] Create docs/comparison.md.
- [ ] Document common error response structure.
- [ ] Document common pagination format.
- [ ] Document API versioning strategy.

---

# EPIC 2 — Business Requirements

## 2.1 Categories

- [ ] Define Category entity.
- [ ] Category must have an Id.
- [ ] Category must have a Name.
- [ ] Category must have a Type.
- [ ] Category Type must be Income or Expense.
- [ ] Category must have CreatedAt.
- [ ] Category Name must not be empty.
- [ ] Category Name must not exceed 100 characters.
- [ ] Category Name must be unique within the same Type.
- [ ] A Category can have multiple Transactions.
- [ ] A Category cannot be deleted while it has Transactions.
- [ ] Category Type cannot be changed while it has Transactions.

## 2.2 Transactions

- [ ] Define Transaction entity.
- [ ] Transaction must have an Id.
- [ ] Transaction must have a Title.
- [ ] Transaction must have an Amount.
- [ ] Transaction must have a CategoryId.
- [ ] Transaction must have a TransactionDate.
- [ ] Transaction must have CreatedAt.
- [ ] Description must be optional.
- [ ] Title must not be empty.
- [ ] Title must not exceed 150 characters.
- [ ] Description must not exceed 500 characters.
- [ ] Amount must be greater than zero.
- [ ] Amount must use decimal precision (18,2).
- [ ] CategoryId must reference an existing Category.
- [ ] Every Transaction must belong to exactly one Category.
- [ ] Transaction Type must be determined by its Category Type.

## 2.3 Financial Calculations

- [ ] Calculate Total Income.
- [ ] Calculate Total Expenses.
- [ ] Calculate Balance.
- [ ] Balance = Total Income - Total Expenses.
- [ ] Income transactions must be included in Total Income.
- [ ] Expense transactions must be included in Total Expenses.
- [ ] Empty transaction collections must return zero totals.
- [ ] Financial calculations must use decimal arithmetic.

## 2.4 Business Rules Validation

- [ ] Reject invalid Category Types.
- [ ] Reject empty Category Names.
- [ ] Reject duplicate Category Name + Type combinations.
- [ ] Reject invalid Transaction Amounts.
- [ ] Reject Transactions with missing Categories.
- [ ] Prevent deleting Categories with Transactions.
- [ ] Prevent changing Category Type when Transactions exist.
- [ ] Validate all business rules at the application level.
- [ ] Enforce important integrity rules at the database level.

---

# EPIC 3 — Database Design & Infrastructure

## 3.1 Database Design

- [ ] Design Categories table.
- [ ] Design Transactions table.
- [ ] Define primary keys.
- [ ] Define foreign keys.
- [ ] Define unique constraints.
- [ ] Define check constraints.
- [ ] Define delete behavior.
- [ ] Define CreatedAt defaults.
- [ ] Define database indexes.
- [ ] Review schema consistency across implementations.

## 3.2 Docker Infrastructure

- [ ] Create infra/docker-compose.yml.
- [ ] Configure PostgreSQL container.
- [ ] Configure database name.
- [ ] Configure database username.
- [ ] Configure database password through environment variables.
- [ ] Configure persistent Docker volume.
- [ ] Configure PostgreSQL health check.
- [ ] Create infra/.env.example.
- [ ] Verify database container startup.
- [ ] Verify database connection.
- [ ] Document database setup commands.

## 3.3 Database Isolation

Create a separate database for each implementation:

- [ ] Create expense_aspnet_db.
- [ ] Create expense_minimal_db.
- [ ] Create expense_drf_db.
- [ ] Create expense_fastapi_db.
- [ ] Verify that all databases are accessible independently.

---

# EPIC 4 — ASP.NET Core Web API (Controllers)

## 4.1 Project Setup

- [ ] Create ASP.NET Core Web API project.
- [ ] Configure PostgreSQL provider for EF Core.
- [ ] Configure application settings.
- [ ] Configure environment variables.
- [ ] Configure dependency injection.
- [ ] Create project folder structure.
- [ ] Configure Swagger / OpenAPI.

## 4.2 Data Layer

- [ ] Create Category model.
- [ ] Create Transaction model.
- [ ] Create AppDbContext.
- [ ] Configure entity relationships.
- [ ] Configure column constraints.
- [ ] Configure unique indexes.
- [ ] Configure decimal precision.
- [ ] Configure delete behavior.
- [ ] Create initial EF Core migration.
- [ ] Apply database migration.
- [ ] Verify generated database schema.

## 4.3 Categories API

- [ ] Create Category DTOs.
- [ ] Create CategoriesController.
- [ ] Implement GET all categories.
- [ ] Implement GET category by ID.
- [ ] Implement POST category.
- [ ] Implement PUT category.
- [ ] Implement DELETE category.
- [ ] Add validation.
- [ ] Add appropriate HTTP status codes.
- [ ] Handle category not found.
- [ ] Handle duplicate categories.
- [ ] Prevent deleting categories with transactions.

## 4.4 Transactions API

- [ ] Create Transaction DTOs.
- [ ] Create TransactionsController.
- [ ] Implement GET all transactions.
- [ ] Implement GET transaction by ID.
- [ ] Implement POST transaction.
- [ ] Implement PUT transaction.
- [ ] Implement DELETE transaction.
- [ ] Validate transaction amount.
- [ ] Validate category existence.
- [ ] Implement category filtering.
- [ ] Implement date range filtering.
- [ ] Implement pagination.
- [ ] Implement sorting.

## 4.5 Financial Summary

- [ ] Create summary DTO.
- [ ] Calculate Total Income.
- [ ] Calculate Total Expenses.
- [ ] Calculate Balance.
- [ ] Implement GET summary endpoint.

---

# EPIC 5 — ASP.NET Core Minimal API

## 5.1 Project Setup

- [ ] Create ASP.NET Core Minimal API project.
- [ ] Configure PostgreSQL provider for EF Core.
- [ ] Configure application settings.
- [ ] Configure environment variables.
- [ ] Configure dependency injection.
- [ ] Create project folder structure.
- [ ] Configure Swagger / OpenAPI.

## 5.2 Data Layer

- [ ] Create Category model.
- [ ] Create Transaction model.
- [ ] Create AppDbContext.
- [ ] Configure entity relationships.
- [ ] Configure constraints and indexes.
- [ ] Create initial EF Core migration.
- [ ] Apply database migration.
- [ ] Verify database schema.

## 5.3 Categories Endpoints

- [ ] Create category route group.
- [ ] Implement GET all categories.
- [ ] Implement GET category by ID.
- [ ] Implement POST category.
- [ ] Implement PUT category.
- [ ] Implement DELETE category.
- [ ] Add request validation.
- [ ] Handle errors and status codes.
- [ ] Prevent deleting categories with transactions.

## 5.4 Transactions Endpoints

- [ ] Create transaction route group.
- [ ] Implement GET all transactions.
- [ ] Implement GET transaction by ID.
- [ ] Implement POST transaction.
- [ ] Implement PUT transaction.
- [ ] Implement DELETE transaction.
- [ ] Validate transaction amount.
- [ ] Validate category existence.
- [ ] Implement category filtering.
- [ ] Implement date range filtering.
- [ ] Implement pagination.
- [ ] Implement sorting.

## 5.5 Financial Summary

- [ ] Create summary response model.
- [ ] Calculate Total Income.
- [ ] Calculate Total Expenses.
- [ ] Calculate Balance.
- [ ] Implement GET summary endpoint.

---

# EPIC 6 — Django REST Framework

## 6.1 Project Setup

- [ ] Create Python virtual environment.
- [ ] Install Django.
- [ ] Install Django REST Framework.
- [ ] Install PostgreSQL driver.
- [ ] Create Django project.
- [ ] Create categories app.
- [ ] Create transactions app.
- [ ] Configure PostgreSQL connection.
- [ ] Configure environment variables.
- [ ] Configure Django REST Framework settings.

## 6.2 Data Layer

- [ ] Create Category model.
- [ ] Create Transaction model.
- [ ] Configure model relationships.
- [ ] Configure database constraints.
- [ ] Configure indexes.
- [ ] Create initial Django migrations.
- [ ] Apply migrations.
- [ ] Verify database schema.

## 6.3 Categories API

- [ ] Create CategorySerializer.
- [ ] Create Category API views.
- [ ] Implement GET all categories.
- [ ] Implement GET category by ID.
- [ ] Implement POST category.
- [ ] Implement PUT category.
- [ ] Implement DELETE category.
- [ ] Add serializer validation.
- [ ] Handle duplicate categories.
- [ ] Prevent deleting categories with transactions.

## 6.4 Transactions API

- [ ] Create TransactionSerializer.
- [ ] Create Transaction API views.
- [ ] Implement GET all transactions.
- [ ] Implement GET transaction by ID.
- [ ] Implement POST transaction.
- [ ] Implement PUT transaction.
- [ ] Implement DELETE transaction.
- [ ] Validate transaction amount.
- [ ] Validate category existence.
- [ ] Implement category filtering.
- [ ] Implement date range filtering.
- [ ] Implement pagination.
- [ ] Implement sorting.

## 6.5 DRF Architecture Comparison

- [ ] Implement Categories using APIView.
- [ ] Implement Categories using Generic Views.
- [ ] Implement Categories using ModelViewSet.
- [ ] Configure DRF Routers.
- [ ] Compare amount of code.
- [ ] Compare validation approaches.
- [ ] Document differences.

## 6.6 Financial Summary

- [ ] Create summary serializer or response structure.
- [ ] Calculate Total Income.
- [ ] Calculate Total Expenses.
- [ ] Calculate Balance.
- [ ] Implement GET summary endpoint.

---

# EPIC 7 — FastAPI

## 7.1 Project Setup

- [ ] Create Python virtual environment.
- [ ] Install FastAPI.
- [ ] Install Uvicorn.
- [ ] Install SQLAlchemy 2.0.
- [ ] Install Pydantic.
- [ ] Install PostgreSQL driver.
- [ ] Install Alembic.
- [ ] Configure environment variables.
- [ ] Create application folder structure.
- [ ] Configure FastAPI application.

## 7.2 Data Layer

- [ ] Create Category SQLAlchemy model.
- [ ] Create Transaction SQLAlchemy model.
- [ ] Create database engine.
- [ ] Create session factory.
- [ ] Create database dependency.
- [ ] Configure relationships.
- [ ] Configure database constraints.
- [ ] Configure indexes.
- [ ] Initialize Alembic.
- [ ] Configure Alembic metadata.
- [ ] Generate initial migration.
- [ ] Apply migration.
- [ ] Verify database schema.

## 7.3 Categories API

- [ ] Create Category Pydantic schemas.
- [ ] Create Categories APIRouter.
- [ ] Implement GET all categories.
- [ ] Implement GET category by ID.
- [ ] Implement POST category.
- [ ] Implement PUT category.
- [ ] Implement DELETE category.
- [ ] Add Pydantic validation.
- [ ] Handle duplicate categories.
- [ ] Prevent deleting categories with transactions.

## 7.4 Transactions API

- [ ] Create Transaction Pydantic schemas.
- [ ] Create Transactions APIRouter.
- [ ] Implement GET all transactions.
- [ ] Implement GET transaction by ID.
- [ ] Implement POST transaction.
- [ ] Implement PUT transaction.
- [ ] Implement DELETE transaction.
- [ ] Validate transaction amount.
- [ ] Validate category existence.
- [ ] Implement category filtering.
- [ ] Implement date range filtering.
- [ ] Implement pagination.
- [ ] Implement sorting.

## 7.5 Financial Summary

- [ ] Create summary response schema.
- [ ] Calculate Total Income.
- [ ] Calculate Total Expenses.
- [ ] Calculate Balance.
- [ ] Implement GET summary endpoint.

---

# EPIC 8 — Shared API Behavior

- [ ] Standardize API route naming.
- [ ] Standardize request payloads.
- [ ] Standardize response payloads.
- [ ] Standardize validation error responses.
- [ ] Standardize not-found responses.
- [ ] Standardize conflict responses.
- [ ] Standardize pagination response.
- [ ] Standardize date formats.
- [ ] Standardize decimal serialization.
- [ ] Verify HTTP status code consistency.
- [ ] Verify all implementations follow the same API contract.

---

# EPIC 9 — Testing

## 9.1 Business Logic Tests

- [ ] Test valid category creation.
- [ ] Test invalid category type.
- [ ] Test empty category name.
- [ ] Test duplicate category.
- [ ] Test valid transaction creation.
- [ ] Test zero transaction amount.
- [ ] Test negative transaction amount.
- [ ] Test missing category.
- [ ] Test category deletion with transactions.
- [ ] Test category type change with transactions.
- [ ] Test income calculation.
- [ ] Test expenses calculation.
- [ ] Test balance calculation.

## 9.2 API Integration Tests

- [ ] Test all Categories endpoints.
- [ ] Test all Transactions endpoints.
- [ ] Test filtering.
- [ ] Test pagination.
- [ ] Test sorting.
- [ ] Test summary endpoint.
- [ ] Test invalid request payloads.
- [ ] Test HTTP status codes.
- [ ] Test error response consistency.

## 9.3 Cross-Framework Tests

- [ ] Prepare shared test cases.
- [ ] Run test cases against ASP.NET Core API.
- [ ] Run test cases against Minimal API.
- [ ] Run test cases against DRF.
- [ ] Run test cases against FastAPI.
- [ ] Compare test results.

---

# EPIC 10 — Advanced Features

- [ ] Add user authentication.
- [ ] Add user authorization.
- [ ] Associate categories with users.
- [ ] Associate transactions with users.
- [ ] Add user-specific financial summaries.
- [ ] Add recurring transactions.
- [ ] Add monthly financial reports.
- [ ] Add budget management.
- [ ] Add transaction search.
- [ ] Add soft deletion if required.

---

# EPIC 11 — Dockerization & Deployment

- [ ] Add Dockerfile for ASP.NET Core API.
- [ ] Add Dockerfile for Minimal API.
- [ ] Add Dockerfile for DRF.
- [ ] Add Dockerfile for FastAPI.
- [ ] Configure Docker networking.
- [ ] Configure database health checks.
- [ ] Configure application startup dependencies.
- [ ] Test each API inside Docker.
- [ ] Document local development commands.
- [ ] Document deployment requirements.

---

# EPIC 12 — Framework Comparison & Final Documentation

## Architecture

- [ ] Compare project structures.
- [ ] Compare routing approaches.
- [ ] Compare dependency injection.
- [ ] Compare service layer patterns.
- [ ] Compare ORM usage.
- [ ] Compare database migrations.

## Developer Experience

- [ ] Compare implementation complexity.
- [ ] Compare amount of boilerplate code.
- [ ] Compare validation approaches.
- [ ] Compare error handling.
- [ ] Compare documentation generation.
- [ ] Compare testing experience.
- [ ] Compare debugging experience.

## Performance

- [ ] Define equivalent benchmark scenarios.
- [ ] Use the same database conditions.
- [ ] Use equivalent query patterns.
- [ ] Measure response latency.
- [ ] Measure throughput.
- [ ] Measure resource usage.
- [ ] Document benchmark methodology.
- [ ] Document performance results.

## Final Deliverables

- [ ] Complete docs/comparison.md.
- [ ] Update root README.md.
- [ ] Update individual project READMEs.
- [ ] Document setup instructions.
- [ ] Document API examples.
- [ ] Document known limitations.
- [ ] Review repository structure.
- [ ] Verify all four implementations run independently.

---

# Definition of Done

A feature is considered complete only when:

- [ ] It follows the shared business requirements.
- [ ] It follows the shared API contract.
- [ ] Validation is implemented.
- [ ] Appropriate HTTP status codes are returned.
- [ ] Database constraints are respected.
- [ ] Automated tests cover the expected behavior.
- [ ] Documentation is updated.
- [ ] The implementation works independently.

---

**Project:** ExpenseTracker

**Purpose:** Practical comparison of ASP.NET Core Web API, Minimal API, Django REST Framework, and FastAPI.

**Status:** In Development

[Post-MVP] Evaluate transaction indexing using EXPLAIN ANALYZE and realistic data volume.

