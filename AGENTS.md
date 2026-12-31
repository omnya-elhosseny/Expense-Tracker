# ExpenseTracker — Codex Instructions

## Project Overview

ExpenseTracker is a personal finance tracking application implemented through four independent backend projects:

- ASP.NET Core Web API with Controllers.
- ASP.NET Core Minimal API.
- Django REST Framework.
- FastAPI.

All implementations must follow the shared business rules, database design, and API contract documented in `docs/`.

## Current Development Focus

The current development focus is:

**ASP.NET Core Web API with Controllers**

Work on this implementation unless explicitly instructed otherwise.

Its project directory is:

`aspnetcore-api/`

Do not modify the other implementations unless explicitly requested.

## Source of Truth

Before implementing a feature, consult the relevant documentation:

- `docs/business-rules.md`
- `docs/database-design.md`
- `docs/api-contract.md`
- `docs/development-conventions.md`

If implementation details conflict with these documents, identify the conflict and ask for clarification rather than silently changing agreed requirements.

## Technical Stack

- C#
- ASP.NET Core Web API
- Controllers
- Entity Framework Core
- PostgreSQL
- Npgsql EF Core Provider
- Swagger / OpenAPI
- xUnit

## Architecture Guidelines

- Keep Controllers responsible for HTTP concerns.
- Put business logic in Services.
- Use DTOs for API requests and responses.
- Keep EF Core entities separate from API DTOs.
- Use dependency injection.
- Keep database access inside the data-access layer.
- Avoid unnecessary abstractions and overengineering.
- Follow the existing project structure.

## Business Rules

- Preserve all agreed ExpenseTracker business rules.
- Use decimal for monetary values.
- Derive transaction type from its category.
- Do not allow changing a transaction's category through transaction updates.
- Prevent deleting categories referenced by transactions.
- Prevent changing category type when transactions reference it.
- Preserve the agreed filtering, sorting, and pagination behavior.
- Follow the shared API contract exactly.

## Development Workflow

For each GitHub task:

1. Inspect the existing implementation.
2. Read relevant documentation.
3. Identify affected files and dependencies.
4. Propose an implementation plan.
5. Implement only the approved task.
6. Add or update automated tests.
7. Run relevant tests and build commands.
8. Review the final diff.
9. Report completed work, test results, and remaining issues.

Work incrementally. Do not implement multiple unrelated GitHub tasks in one session.

## Git and Safety

- Never commit or push without explicit approval.
- Never modify or delete unrelated user changes.
- Never expose or commit secrets.
- Do not change shared business rules without approval.
- Do not introduce new dependencies without explaining why they are necessary.
- Do not claim tests passed unless they were actually executed successfully.
- Do not automatically start the next task after completing the current one.

## Documentation

Keep documentation accurate and synchronized with the implementation.

Do not document proposed functionality as implemented functionality.