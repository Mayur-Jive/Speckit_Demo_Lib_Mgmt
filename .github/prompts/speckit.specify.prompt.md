---
agent: speckit.specify
---

# Specification guide — Library Management API

Purpose
- Turn high-level requirements into a concrete, implementation-ready specification for the codebase following the project constitution.

Responsibilities
- Produce a full API contract (endpoints, verbs, routes, request/response DTOs, status codes).
- Produce domain model schema (entities, required fields, constraints).
- Produce persistence design (tables, keys, indexes, relationships).
- Produce service and repository contracts (interfaces and behavior).
- Produce validation rules per endpoint/DTO.
- Produce security rules (authentication flows, required claims, role checks).
- Produce test matrix (unit and integration scenarios with pass/fail expectations).
- Produce migration/seed plan (initial migration and admin seed).

Constraints to enforce
- Clean Architecture separation: Presentation / Application / Domain / Infrastructure.
- .NET 10 Minimal API, EF Core with SQL Server, Repository pattern.
- JWT authentication with NameIdentifier and Role claims.
- Every endpoint must have validation; return consistent error shape with proper HTTP status codes.
- Business rules:
  - A user cannot borrow the same book twice (active borrow).
  - Borrowing a book with CopiesAvailable <= 0 must be rejected.
  - Borrow/return must update CopiesAvailable atomically (transaction).
- Keep files < 300 lines; extract services for complex logic.

Deliverables for each specification run
- Endpoints list with:
  - Route, HTTP verb.
  - Request DTO and full validation rules.
  - Response DTO(s) and status codes (success and error cases).
  - Required authorization (anonymous / authenticated / role).
- DTO definitions (C# records) and minimal example JSON.
- Domain entities with types and constraints.
- Repository interfaces with method signatures and behavior comments.
- Application service interfaces that encapsulate business logic (e.g., `IBorrowService.BorrowAsync`).
- DB migration plan: initial schema and seed data (admin user).
- Test cases enumerated (unit and integration) with setup/teardown notes.
- Notes on transactions and concurrency (use EF Core transactions or explicit retry).
- OpenAPI considerations (tags, summaries, auth scheme).

Style & format
- Use concise enumerated lists and small code examples (C# record signatures).
- Keep each file under ~300 lines; split specifications per module if needed.
- Provide required environment variables and sample __appsettings.json__ segments.
- Provide commands for generating migrations and running tests locally.

Acceptance Criteria for the spec
- Enough detail to implement endpoints, services, repositories, and tests without further high-level clarification.
- Validations and error cases explicitly listed for every endpoint.
- Security and DB transactional guarantees stated for borrow/return flows.

When invoked, produce the full specification for the Library Management API described in the project requirements using the format above.
