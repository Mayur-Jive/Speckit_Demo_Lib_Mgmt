---
agent: speckit.constitution
---

# Project Constitution

Follow these rules for all new code, PRs and agent guidance:

- Architecture
  - Use Clean Architecture (separate Presentation, Application, Domain, Infrastructure).
  - Keep layers independent and depend on abstractions (interfaces) only.

- Platform & Framework
  - Use .NET 10 Minimal API for HTTP endpoints.
  - Target SQL Server for persistence (use EF Core with SQL Server provider in Infrastructure).

- Security
  - Use JWT Authentication for all protected endpoints.
  - Validate and sanitize inputs before use.

- Endpoints & Validation
  - Every endpoint must include request validation (use FluentValidation or equivalent).
  - Return consistent error shapes and proper HTTP status codes.

- Data Access
  - Use the Repository pattern for data access abstractions.
  - Prefer unit-of-work or transaction abstractions in Infrastructure when needed.

- Testing
  - Unit tests are mandatory for Application and Domain logic (use xUnit or NUnit).
  - Integration tests are mandatory for API surface and data access (use WebApplicationFactory/TestServer and a disposable test database or SQL Server container).
  - Tests must run in CI and be repeatable.

- Code Quality & Size
  - Avoid huge files: keep files under 300 lines where possible. Split responsibilities into small classes.
  - Follow SOLID principles, use DI for dependencies.
  - Ensure clear separation of concerns and small, focused methods.

- CI/CD & Dev Experience
  - Include scripts or docs for local dev (migrations, running tests, DB setup).
  - Ensure migrations are part of repo or generated reproducibly.

- Misc
  - Use consistent logging and structured error handling.
  - Document public APIs (small README or OpenAPI).
