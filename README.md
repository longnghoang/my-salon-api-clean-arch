# MySalon (Clean Architecture)

A .NET 10 learning solution demonstrating Clean Architecture with lightweight CQRS (explicit Command/Query handlers, no MediatR) and EF Core + SQL Server.

## Solution Structure & Dependency Rule

Dependencies always point **inward** toward the domain:

```text
MySalon.WebApi          ──► MySalon.Application, MySalon.Infrastructure
MySalon.Infrastructure  ──► MySalon.Application
MySalon.Application     ──► MySalon.Domain
MySalon.Domain          ──► (no dependencies)
MySalon.UnitTests       ──► MySalon.Domain, MySalon.Application
```

| Project | Purpose |
|---|---|
| `src/MySalon.Domain` | Pure C# entities, invariants, and domain exceptions (`Customer`, `Entity`, `DomainException`). Zero framework or NuGet dependencies. |
| `src/MySalon.Application` | Use cases as explicit `ICommandHandler` / `IQueryHandler` classes, `Result` / `Error` types, DTOs, and persistence interfaces (`ICustomerRepository`, `IUnitOfWork`). |
| `src/MySalon.Infrastructure` | EF Core `MySalonDbContext`, SQL Server configuration, entity configurations, and repository implementations. |
| `src/MySalon.WebApi` | Composition root (`Program.cs`), thin `CustomersController`, HTTP request contracts, and `GlobalExceptionHandler` (ProblemDetails). |
| `tests/MySalon.UnitTests` | xUnit tests covering domain invariants and application handlers using in-memory fakes. |

## Starter Slice Flow (`Customers`)

```text
HTTP Request
  └─► CustomersController (WebApi)
        └─► ICommandHandler / IQueryHandler (Application)
              ├─► Customer entity invariants (Domain)
              └─► ICustomerRepository / IUnitOfWork (Application interface)
                    └─► CustomerRepository / MySalonDbContext (Infrastructure, SQL Server)
```

Endpoints:
- `GET /api/customers`
- `GET /api/customers/{id}`
- `POST /api/customers`
- `PUT /api/customers/{id}`
- `DELETE /api/customers/{id}`

## Build & Test

```bash
dotnet build
dotnet test
```

## Database Setup (SQL Server)

This API connects directly to the existing `MySalon` SQL Server database (for example, the `Customer` table managed by `my-salon-api`). Because the schema is already managed by the existing repository, **do not run new EF Core migrations** from this solution.

Update `ConnectionStrings:DefaultConnection` in `src/MySalon.WebApi/appsettings.Development.json` (or via `dotnet user-secrets`) to point to your SQL Server instance.

Key `Customer` table details:
- Table name: `Customer` (singular)
- Primary key: `Id` (`bigint`, `IDENTITY(1, 1)`)
- `Code`: computed column (`CONCAT('KH-', [Id])`, max length `10`)

## Run the API

```bash
dotnet run --project src/MySalon.WebApi
```

Use `src/MySalon.WebApi/MySalon.WebApi.http` to try the CRUD endpoints, or open the interactive **Scalar API Reference** at `/scalar` (OpenAPI spec at `/openapi/v1.json`) when running in Development.
