# Library Management API — Specification

Overview
- Clean Architecture: Presentation (Minimal API) / Application / Domain / Infrastructure.
- Platform: .NET 10 Minimal API, EF Core (SQL Server).
- Auth: JWT bearer tokens including NameIdentifier and Role claims.
- Validation: FluentValidation for every request DTO.
- Persistence: Repository pattern + EF Core DbContext.
- Tests: Unit tests (xUnit) + Integration tests (WebApplicationFactory). CI must run both.
- Files kept small; services encapsulate business rules (borrow/return).

Error shape
- Consistent JSON error:
{
  "errors": [
    { "code": "string", "message": "string", "field": "string?" }
  ]
}

1) Endpoints (route, method, auth, DTOs, validations, responses)

- POST /auth/register
  - Auth: anonymous
  - Request: `RegisterRequest { string UserName, string Password }`
  - Validation:
    - `UserName` required, min 3.
    - `Password` required, min 6.
  - Behavior:
    - Creates Member user (Admin creation via seed or admin-only endpoint if added).
    - Hash password (SHA256 or stronger).
    - Persist user and enforce unique username.
  - Responses:
    - 201 Created: `AuthResponse { string Token, string UserName, string Role }`
    - 400 BadRequest: validation errors or "User already exists" error.

- POST /auth/login
  - Auth: anonymous
  - Request: `LoginRequest { string UserName, string Password }`
  - Validation: both required.
  - Behavior: Validate credentials -> issue JWT.
  - Responses:
    - 200 OK: `AuthResponse`
    - 401 Unauthorized: invalid credentials.

- POST /books
  - Auth: Role = Admin
  - Request: `CreateBookRequest { string Title, string Author, string Isbn, int Copies }`
  - Validation:
    - `Title`, `Author`, `Isbn` required.
    - `Copies` >= 0.
  - Responses:
    - 201 Created: `BookDto { Guid Id, string Title, string Author, string Isbn, int CopiesAvailable }`
    - 400 BadRequest: validation errors or duplicate ISBN.
    - 401/403: auth errors.

- PUT /books
  - Auth: Role = Admin
  - Request: `UpdateBookRequest { Guid Id, string Title, string Author, string Isbn, int Copies }`
  - Validation:
    - Id required, Title/Author/Isbn required, Copies >= 0.
  - Responses:
    - 204 NoContent on success.
    - 404 NotFound if book missing.
    - 400 BadRequest: validation or ISBN uniqueness conflict.

- DELETE /books/{id:guid}
  - Auth: Role = Admin
  - Responses:
    - 204 NoContent
    - 404 NotFound

- GET /books/search?q={query}
  - Auth: anonymous
  - Query param `q` optional
  - Responses:
    - 200 OK: list of `BookDto`

- POST /borrow
  - Auth: authenticated (any role)
  - Request: `BorrowRequest { Guid BookId }`
  - Validation:
    - BookId required, valid GUID.
  - Business rules:
    - If `CopiesAvailable <= 0` -> reject 400 "Book unavailable".
    - If user has an active borrow for same BookId -> reject 400 "Already borrowed".
    - Otherwise: decrement CopiesAvailable and create BorrowRecord atomically.
  - Responses:
    - 200 OK (or 201 Created with resource link).
    - 404 NotFound if book missing.
    - 400 BadRequest for business rule violations.

- POST /borrow/return
  - Auth: authenticated
  - Request: `ReturnRequest { Guid BookId }`
  - Validation: BookId required.
  - Behavior:
    - Find active BorrowRecord (UserId + BookId + ReturnedAt == null).
    - If none -> 400 "No active borrow found".
    - Otherwise set ReturnedAt, increment CopiesAvailable atomically.
  - Responses:
    - 200 OK
    - 400 BadRequest
    - 404 NotFound if book missing (optional - but borrow record logic handles this).

2) DTO definitions (C# records)

- Auth
- Book
- Borrow

3) Domain entities

- `User`
  - `Guid Id` (PK)
  - `string UserName` (unique, not null)
  - `string PasswordHash` (not null)
  - `Role Role` (enum: Admin, Member)
- `Book`
  - `Guid Id` (PK)
  - `string Title` (not null)
  - `string Author` (not null)
  - `string Isbn` (unique, not null)
  - `int CopiesAvailable` (>= 0)
  - optional: `byte[] RowVersion` (rowversion) for concurrency
- `BorrowRecord`
  - `Guid Id` (PK)
  - `Guid UserId` (FK)
  - `Guid BookId` (FK)
  - `DateTime BorrowedAt`
  - `DateTime? ReturnedAt`

4) Persistence design (tables & indexes)
- Tables: Users, Books, BorrowRecords
- Indexes:
  - Users(UserName) unique
  - Books(Isbn) unique
  - BorrowRecords(UserId, BookId, ReturnedAt) index for active-lookup
- Optional: Book.RowVersion (SQL rowversion) for concurrency control

5) Repository interfaces (signatures & behavior)

- IUserRepository
- IBookRepository
- IBorrowRepository

- Behavior: Add creates borrow record; GetActiveBorrowAsync returns single active record if exists.

6) Application service contracts (encapsulate business rules)

- IAuthService
- IBorrowService
- IBookService (optional)

- Behavior:
  - `BorrowAsync` must:
    - check book exists
    - check CopiesAvailable > 0
    - check no active borrow for user+book
    - perform decrement + add BorrowRecord inside a transaction
  - `ReturnAsync` must:
    - find active borrow
    - set ReturnedAt and increment CopiesAvailable inside transaction

7) Validation rules (FluentValidation)
- `RegisterRequestValidator`
  - RuleFor(UserName).NotEmpty().MinimumLength(3)
  - RuleFor(Password).NotEmpty().MinimumLength(6)
- `LoginRequestValidator`
  - NotEmpty for both
- `CreateBookRequestValidator` / `UpdateBookRequestValidator`
  - Title/Author/Isbn NotEmpty
  - Copies >= 0
- `BorrowRequestValidator` / `ReturnRequestValidator`
  - BookId != Guid.Empty

8) Security rules
- JWT must include:
  - ClaimTypes.NameIdentifier (user id)
  - ClaimTypes.Name (username)
  - ClaimTypes.Role (role)
- Protect endpoints:
  - Book mutations require Role = Admin
  - Borrow endpoints require authenticated user
- Token signing: Symmetric key (store in secret), validate signing key; prefer ValidateIssuer & ValidateAudience in prod
- Secure `Jwt:Key` via CI secrets and environment vars.

9) Transactions & concurrency
- Borrow and Return must be atomic:
  - Use EF Core transaction (BeginTransactionAsync) in IBorrowService implementation.
  - Sequence:
    - start transaction
    - reload Book row with FOR UPDATE (EF Core uses serializable? use SELECT then set and SaveChanges in same transaction)
    - check CopiesAvailable -> modify
    - create / update BorrowRecord
    - SaveChangesAsync and commit
- Concurrency control:
  - Option A: Use SQL rowversion column on Book and handle DbUpdateConcurrencyException to retry.
  - Option B: Serialize operations with transactions + proper isolation level.
- Consider optimistic retry: attempt up to N times on concurrency conflict.

10) DB migration & seed plan
- Create EF Core migration `Initial` from Infrastructure project.
- Schema created:
  - Users (Id PK, UserName unique, PasswordHash, Role)
  - Books (Id PK, Title, Author, Isbn unique, CopiesAvailable, RowVersion)
  - BorrowRecords (Id PK, UserId FK, BookId FK, BorrowedAt, ReturnedAt)
- Seed:
  - Insert Admin user with configurable password via env var `SEED_ADMIN_PASSWORD` (hash it).
  - Optionally seed sample books.
- Commands:
  - dotnet tool install --global dotnet-ef
  - dotnet ef migrations add Initial -p src/Library.Infrastructure -s src/Library.Api
  - dotnet ef database update -p src/Library.Infrastructure -s src/Library.Api

11) Environment variables / appsettings (sample)
- ConnectionStrings__DefaultConnection
- Jwt__Key
- Jwt__Issuer
- Jwt__Audience
- SEED_ADMIN_USER (e.g., "admin")
- SEED_ADMIN_PASSWORD

appsettings.json sample:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LibraryDb;Trusted_Connection=True;"
  },
  "Jwt": {
    "Key": "supersecretkey!",
    "Issuer": "library-api",
    "Audience": "library-users"
  },
  "SeedAdminUser": "admin",
  "SeedAdminPassword": "adminpass"
}
```

12) Test matrix

Unit tests (xUnit)
- Validators
  - RegisterRequestValidator: fail short username/password; pass valid.
  - CreateBookRequestValidator: fail empty fields; pass valid.
- AuthService
  - RegisterAsync: throws when username exists.
  - ValidateCredentialsAsync: returns null on bad creds; returns user on good creds.
- BorrowService (with mocked repos)
  - BorrowAsync rejects when CopiesAvailable == 0.
  - BorrowAsync rejects when active borrow exists.
  - BorrowAsync decrements and creates record.
  - ReturnAsync sets ReturnedAt and increments CopiesAvailable.

Integration tests (WebApplicationFactory)
- Flow: register -> login -> create book (seed admin or use Admin token) -> member borrows book -> cannot borrow same book twice -> cannot borrow when CopiesAvailable 0 -> return book -> can borrow again.
- Tests should run against disposable DB:
  - In CI: start SQL Server service (container) and pass connection string via env.
  - Locally: use LocalDB or container.
- Setup/Teardown:
  - Use `EnsureCreated` or run migrations before suite.
  - Clean DB between tests: truncate tables or use per-test database (unique DB name using GUID) to avoid state coupling.

13) OpenAPI considerations
- Add Swagger with JWT support:
  - Configure Authorization header Bearer scheme in Swagger UI.
  - Provide tag/grouping: Auth, Books, Borrow.
  - Add summaries & response types for endpoints.

14) CI (GitHub Actions) notes
- Use a job that starts SQL Server container service (mcr.microsoft.com/mssql/server).
- Wait for DB readiness (healthcheck).
- Set env: `ConnectionStrings__DefaultConnection` and `Jwt__Key`.
- Run `dotnet test` for all tests.
- Use secrets for SA password & Jwt key.

15) Implementation & coding guidelines
- Keep files under ~300 lines.
- Endpoints should be thin; move business logic into services.
- Repositories should be focused and small.
- Add logging for operations and errors.
- Handle exceptions globally (map to error shape).
- Use DI for all dependencies.
- Avoid storing plain passwords; hash and salt in production (use ASP.NET Identity or Argon2/Bcrypt).

Acceptance criteria
- All endpoints implemented with validators and tests.
- Borrow/Return atomic and enforce business rules.
- CI runs successful tests against SQL Server container.
- No file > 300 lines; services separate concerns.