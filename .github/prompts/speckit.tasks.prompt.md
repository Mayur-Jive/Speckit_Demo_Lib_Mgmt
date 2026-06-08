---
agent: speckit.tasks
---

# Task backlog — Library Management API

Purpose
- Provide actionable, prioritized tasks to implement, test and ship the Library Management API following the project constitution.

Format
- Each task: id, title, description, priority (P0/P1/P2), estimate (hrs), acceptance criteria, commands/notes.

Tasks

- TASK-001: Wire solution & projects
  - Description: Create solution and projects: Library.Api, Library.Application, Library.Domain, Library.Infrastructure, tests (unit/integration). Add project references.
  - Priority: P0
  - Estimate: 1-2h
  - Acceptance: Solution builds; projects reference correctly; CI restore passes.

- TASK-002: EF Core initial migration
  - Description: Add EF Core packages, create `Initial` migration for Users, Books, BorrowRecords; include rowversion for Book.
  - Priority: P0
  - Estimate: 2h
  - Acceptance: `dotnet ef database update` creates tables; schema matches spec.

- TASK-003: Seed admin user & sample books
  - Description: Seed admin user (env var protected password) and 5 sample books during startup/migration.
  - Priority: P0
  - Estimate: 1h
  - Acceptance: Admin can login with seeded credentials; sample books exist.

- TASK-004: Implement repositories & DbContext
  - Description: Implement EF Core `LibraryDbContext`, `UserRepository`, `BookRepository`, `BorrowRepository` per interfaces.
  - Priority: P0
  - Estimate: 3h
  - Acceptance: Repositories pass unit tests (mocks) and integration tests can read/write.

- TASK-005: Implement application services
  - Description: Implement `AuthService`, `BookService`, `BorrowService` encapsulating business rules and transactions.
  - Priority: P0
  - Estimate: 4h
  - Acceptance: Business rules enforced in unit tests; Borrow/Return use EF transaction.

- TASK-006: Minimal API endpoints
  - Description: Add Minimal API endpoints with DI, auth, role attributes, and FluentValidation.
  - Priority: P0
  - Estimate: 3h
  - Acceptance: Endpoints respond as specified; validators run; Swagger shows endpoints.

- TASK-007: FluentValidation validators
  - Description: Add validators for all request DTOs and register auto-validation.
  - Priority: P0
  - Estimate: 1h
  - Acceptance: Validator unit tests pass.

- TASK-008: JWT configuration & Token service
  - Description: Implement token generation/validation, include NameIdentifier and Role claims; wire auth middleware.
  - Priority: P0
  - Estimate: 1.5h
  - Acceptance: Login returns token; secured endpoints accept token.

- TASK-009: Unit tests
  - Description: Write xUnit tests for validators, AuthService, BorrowService (use mocked repositories).
  - Priority: P0
  - Estimate: 4h
  - Acceptance: Local `dotnet test` unit tests pass.

- TASK-010: Integration tests
  - Description: Create WebApplicationFactory tests covering register/login, book create (admin), borrow/return flows and failure cases. Use disposable DB (per-test DB or clean between tests).
  - Priority: P0
  - Estimate: 5h
  - Acceptance: Integration tests pass against test SQL Server in CI.

- TASK-011: CI pipeline
  - Description: GitHub Actions pipeline: restore, build, start SQL Server service, run migrations, run tests.
  - Priority: P0
  - Estimate: 2-3h
  - Acceptance: PR run shows green tests.

- TASK-012: Concurrency & retries
  - Description: Implement optimistic concurrency (rowversion) on books and retry on DbUpdateConcurrencyException for borrow flow.
  - Priority: P1
  - Estimate: 2h
  - Acceptance: Concurrency unit test simulates conflict and eventual success or clear failure.

- TASK-013: Error handling & logging
  - Description: Add global exception mapping to error shape and structured logging.
  - Priority: P1
  - Estimate: 1.5h
  - Acceptance: Exceptions map to consistent JSON error shape; logs contain correlation.

- TASK-014: Documentation & README
  - Description: Add README with run, migrations, test, env variables, and Swagger instructions.
  - Priority: P1
  - Estimate: 1h
  - Acceptance: Developer can follow README to run API and tests.

- TASK-015: Cleanup & file-size checks
  - Description: Ensure files < 300 lines; refactor large files into services/classes.
  - Priority: P1
  - Estimate: 1-2h
  - Acceptance: No file > 300 lines.

Quick commands
- Restore & build: `dotnet restore && dotnet build`
- Add migrations: `dotnet ef migrations add Initial -p src/Library.Infrastructure -s src/Library.Api`
- Update DB: `dotnet ef database update -p src/Library.Infrastructure -s src/Library.Api`
- Run tests: `dotnet test`

Notes
- Prioritize tasks TASK-001..TASK-011 for first iteration.
- Use CI secrets for SA password and Jwt key.
- Use per-test DB naming in integration tests to avoid data races.

If you want, I can:
- Create issues/tasks in a chosen tracker format (GitHub issues, Azure Boards).
- Generate the code for TASK-005 (`BorrowService`) next.
