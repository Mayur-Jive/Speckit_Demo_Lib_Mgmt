---
agent: speckit.plan
---

# Implementation Plan — Library Management API

Goal: Deliver a production-ready Library Management API following the project constitution (Clean Architecture, .NET 10 Minimal API, SQL Server, JWT, repository pattern, validators, unit + integration tests).

Milestones
- M1: Project wiring and core domain (entities, interfaces, projects) — done.
- M2: Infrastructure (EF Core DbContext, repositories, JWT service) — done.
- M3: Application services, DTOs, validators — done.
- M4: API surface (Minimal endpoints, DI, auth/roles) — done.
- M5: Tests: unit tests for validators/services, integration tests using WebApplicationFactory and disposable DB — implement and run in CI.
- M6: Migrations, seed data (create admin), and local dev scripts.
- M7: CI pipeline to run build, migrations, unit & integration tests in a SQL Server container.
- M8: Hardening: move business rules to services, add logging, add OpenAPI details, production-ready config.

Task list (short)
- Tests
  - Unit: validators, AuthService logic, repository mocks. (xUnit + FluentValidation.TestHelper)
  - Integration: end-to-end flows (register/login/create book/borrow/return) using WebApplicationFactory. Use a disposable SQL Server (container) or ephemeral LocalDB.
  - Add test fixtures to reset DB between tests.

- Database
  - Add EF Core migrations for initial schema.
  - Create seed: admin user (env secret for password) and some sample books.
  - Add `dotnet ef` CLI usage docs and Make/NuGet scripts.

- CI
  - GitHub Actions job to start SQL Server service, set connection string env vars, run `dotnet test`.
  - Ensure health checks and retry wait for SQL Server.

- Security & Config
  - Keep `Jwt:Key` in secrets; use strong key in prod.
  - Ensure token claims include NameIdentifier and Role.
  - Enforce role attributes on endpoints (Admin for book mutations).

- Business rules to enforce
  - Single active borrow per user+book.
  - Reject borrow when `CopiesAvailable <= 0`.
  - Increase/decrease `CopiesAvailable` in same transaction as BorrowRecord creation/update (wrap in a transaction in repository/service).

- Code quality
  - Keep files < 300 lines; extract services for borrow/book logic.
  - Add logging and consistent error responses (standard error shape).
  - Add XML/README docs for public behavior and how to run locally.

Commands & developer steps
- Restore / build:
  - dotnet restore
  - dotnet build
- Create migrations:
  - dotnet tool install --global dotnet-ef
  - dotnet ef migrations add Initial -p src/Library.Infrastructure -s src/Library.Api
  - dotnet ef database update -p src/Library.Infrastructure -s src/Library.Api
- Run API:
  - dotnet run --project src/Library.Api
- Run tests locally:
  - dotnet test

Acceptance criteria
- All endpoints implemented and validated.
- Unit tests cover validators and application logic.
- Integration tests exercise register/login and borrow flow (including failure cases).
- CI passes on push with DB service and tests green.
- No file exceeds ~300 lines; services and responsibilities separated.

Next immediate deliverable (choose one)
- Implement EF Core migrations + seed admin.
- Add comprehensive unit tests for services and validators.
- Add integration tests (borrow/return scenarios) with DB reset.
- Create GitHub Actions CI configuration (ready-to-run).
