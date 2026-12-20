# Development Conventions

## 1. Purpose

This document defines the development standards and conventions followed across all ExpenseTracker implementations.

The project has four backend implementations:

1. ASP.NET Core Web API
2. ASP.NET Core Minimal API
3. Django REST Framework
4. FastAPI

Each implementation may follow its framework-specific conventions, but all implementations must maintain consistent business behavior, database design, and API contracts.

## 2. General Principles

- Follow clean, readable, and maintainable code practices.
- Keep business logic separate from HTTP request handling.
- Avoid unnecessary complexity and overengineering.
- Follow the conventions and recommended practices of each framework.
- Keep all four implementations consistent with the documented business requirements.
- Do not introduce business rules that conflict with `business-rules.md`.
- Do not change the shared API behavior without updating `api-contract.md`.

## 3. Naming Conventions

### General

- Use meaningful and descriptive names.
- Avoid unclear abbreviations.
- Use English for identifiers, comments, and documentation.
- Follow the naming conventions of the selected programming language.

### C#

- PascalCase for classes, methods, properties, and public members.
- camelCase for local variables and parameters.
- Use descriptive names for interfaces and services.

### Python

- PascalCase for classes.
- snake_case for functions, variables, and modules.
- UPPER_SNAKE_CASE for constants.

### API

- Use plural nouns for collection resources.
- Use lowercase, plural resource names.
- Use camelCase for JSON properties and query parameters.

## 4. Code Organization

- Organize code by responsibility.
- Separate HTTP handling, business logic, and data access.
- Keep database configuration separate from business logic.
- Avoid putting all application logic in controllers, endpoints, or views.
- Keep shared project documentation inside the root `docs/` directory.
- Follow the recommended project structure of each framework.

## 5. API Development Conventions

All implementations must follow the shared API contract.

- Use RESTful resource-oriented endpoints.
- Use HTTP methods according to their intended semantics.
- Use appropriate HTTP status codes.
- Use JSON for request and response bodies.
- Use camelCase for JSON properties.
- Use ISO 8601 (`YYYY-MM-DD`) for date-only values.
- Keep response structures consistent across implementations.
- Apply the same filtering, sorting, and pagination behavior.
- Use the documented error response structure.
- Do not expose internal exception details to API consumers.

Refer to `api-contract.md` for endpoint definitions and response schemas.

## 6. Database Conventions

All implementations use PostgreSQL.

- Maintain the shared database schema defined in `database-design.md`.
- Use the same table and column names across implementations.
- Use appropriate database constraints to protect data integrity.
- Use foreign keys to enforce relationships.
- Use NUMERIC for monetary values instead of floating-point types.
- Use database migrations to manage schema changes.
- Avoid duplicating business data unnecessarily.
- Use parameterized queries or ORM-generated queries.
- Do not commit database credentials or secrets.

Each implementation must use its own database:

- `expense_aspnet_db`
- `expense_minimal_db`
- `expense_drf_db`
- `expense_fastapi_db`

## 7. Validation and Error Handling

- Validate incoming data before performing business operations.
- Apply the same business validation rules across all implementations.
- Return consistent error response structures.
- Use appropriate HTTP status codes for validation failures and resource conflicts.
- Do not expose stack traces, database credentials, or internal implementation details.
- Handle unexpected errors through centralized error-handling mechanisms where supported.

Refer to `business-rules.md` for business validation requirements.

## 8. Database Access and Transactions

- Use the ORM and database access patterns recommended by each framework.
- Keep database access logic out of HTTP handlers when practical.
- Manage database sessions and connections properly.
- Ensure database sessions are released after use.
- Use database transactions when multiple operations must succeed or fail together.
- Avoid unnecessary database queries.
- Prevent common performance issues such as N+1 queries when applicable.

## 9. Testing Conventions

- Write automated tests for important business behavior.
- Test successful operations and failure scenarios.
- Test validation rules and boundary conditions.
- Test database-related behavior.
- Ensure API responses match the shared API contract.
- Keep tests independent and repeatable.
- Do not rely on production data for automated tests.

## 10. Git and Version Control

- Use meaningful commit messages that describe the changes.
- Keep commits focused on a single logical change.
- Do not commit secrets, local environment files, or generated artifacts.
- Keep `.env.example` files updated when environment variables change.
- Update relevant documentation when requirements or implementation behavior changes.

Suggested commit message format:

`type: short description`

Examples:

- `feat: add category endpoints`
- `fix: prevent deletion of referenced categories`
- `test: add transaction validation tests`
- `docs: update API contract`

Common types:

- `feat`: New functionality.
- `fix`: Bug fixes.
- `test`: Testing changes.
- `refactor`: Code restructuring without behavior changes.
- `docs`: Documentation changes.
- `chore`: Maintenance tasks.

## 11. Documentation

- Document important architectural and implementation decisions.
- Keep API documentation synchronized with actual behavior.
- Update business rules when requirements change.
- Document setup and execution instructions for each implementation.
- Provide examples where they improve clarity.

## 12. Cross-Implementation Consistency

The four implementations are independent applications, but they represent the same product.

Therefore:

- Business rules must remain consistent.
- Database schemas must remain equivalent.
- API endpoints and response contracts must remain consistent.
- Validation behavior must remain consistent.
- Filtering, sorting, and pagination must produce equivalent results.
- Framework-specific implementation details may differ when necessary.

The shared documentation is the reference for expected behavior across all implementations.