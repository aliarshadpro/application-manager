# Architecture

Architecture, configuration and conventions for this repository.

## Overview

Role-Based Access Control (RBAC) application manager built with .NET 10 and Angular 21. It manages users, roles, permissions, tenants, applications/services, subscriptions, and dynamic YARP proxy routes with multi-tenant support. All projects use the `AliArshadPro.ApplicationManager.*` namespace and assembly prefix.

The solution file is `AliArshadPro.ApplicationManager.slnx` (XML-format `.slnx`, not `.sln`).

## Architecture

### Two-Gateway Security Model

All client traffic flows through `AliArshadPro.ApplicationManager.ApiGateway` (YARP reverse proxy) → `AliArshadPro.ApplicationManager.Api` (backend). This split has a critical security implication:

- **Gateway** (`AliArshadPro.ApplicationManager.ApiGateway`): Authenticates JWT tokens, extracts user claims, and forwards them as trusted headers (`X-User-Id`, `X-User-Name`, `X-User-Roles`, `X-User-Permissions`, `X-Internal-Signature`, `X-Tenant-Id`) to the backend.
- **Backend** (`AliArshadPro.ApplicationManager.Api`): Does **not** validate JWTs directly. Instead, `InternalAuthenticationMiddleware` reconstructs the `ClaimsPrincipal` from those trusted headers. Direct calls to the backend without a valid `X-Internal-Signature` header are rejected with 401.
- **Signature**: `GatewayIdentitySignature` (Common/Helpers) is an HMAC over `X-Internal-Timestamp` (valid ±5 min) and every identity header the backend turns into claims. The gateway strips client-supplied identity headers before signing. When the backend starts trusting a new header, add it to `SignedHeaders`, or it can be spoofed. In API integration tests, create clients with `CreateDefaultClient(new GatewaySignatureHandler())`.

Public paths that bypass authentication (auth endpoints, `/scalar`, `/openapi`) are defined in both `SelectiveAuthenticationMiddleware` (gateway) and `InternalAuthenticationMiddleware` (backend) — keep these lists in sync when adding public routes. The backend matches whole-segment prefixes (`/connect`, `/scalar`, `/openapi`); the gateway matches substrings because proxied paths carry a route prefix such as `/manager`, so the backend check is the one that enforces it.

Gateway middleware pipeline (see `AliArshadPro.ApplicationManager.ApiGateway/Program.cs`): `UseCors` → `UseHttpsRedirection` → `UseRouting` → `UseAuthentication` → `UseAuthorization` → `SelectiveAuthenticationMiddleware` → `TokenToHeaderMiddleware` → `PermissionVerificationMiddleware` → `UseRateLimiter`. `PermissionVerificationMiddleware` only enforces permissions whose `ApiEndpoint` + `HttpVerb` are set in the DB (matched against the gateway path, including the route prefix); unmapped requests pass through. Seeded manager permissions are unmapped: the backend enforces them with `[Authorize(Policy = ...)]`. See `ApiGateway/Docs/PermissionVerificationMiddleware.md`.

### YARP Dynamic Proxy

The gateway uses YARP for reverse proxying. Routes and clusters are persisted as `Cluster` / `Route` entities in `AliArshadPro.ApplicationManager.Domain` and loaded at startup via `DatabaseProxyConfigSynchronizer`. After writes to proxy config in `AliArshadPro.ApplicationManager.Api`, the API notifies the gateway at `POST /api/v1/proxy/refresh` to reload. The in-memory provider is `DynamicProxyConfigProvider`. When adding YARP routes/clusters, update both the persistence layer and the in-memory provider consistently.

### Backend Layer Structure

```
Api/
  Core/
    AliArshadPro.ApplicationManager.Domain/         # Entities, no dependencies
    AliArshadPro.ApplicationManager.Application/    # CQRS handlers (Cortex.Mediator), DTOs, validators, Mapperly mappers
  Infrastructure/
    AliArshadPro.ApplicationManager.Persistence/    # EF Core, ApplicationDbContext, migrations
    AliArshadPro.ApplicationManager.Identity/       # OpenIddict, permission rules, tenant/user services
    AliArshadPro.ApplicationManager.EmailIntegration/
    AliArshadPro.ApplicationManager.SmsGatewayIntegration/
  Presentation/
    AliArshadPro.ApplicationManager.Api/            # Controllers, middlewares, OpenAPI config
  Common/
    AliArshadPro.ApplicationManager.Common/         # Shared utilities and configs
  Workers/
    AliArshadPro.ApplicationManager.MigrationService/  # DB migration worker
  Tests/                    # All test projects (unit + integration + smoke)
  Documentation/            # Backend-specific docs (e.g. RollbackMechanism.md)
```

**CQRS Mediator**: Uses `Cortex.Mediator` (not MediatR). Handlers are registered by scanning the `Api`, `Application`, and `Common` assemblies.

**OpenIddict**: Issues JWT tokens at `connect/token`. The ApiGateway validates these JWTs; the backend uses `UseLocalServer()` OpenIddict validation. Both services share the same `SigningKey` and `EncryptionKey` from `appsettings.json` under `JwtOptions` (backend) / `Identity` (gateway).

**Permissions**: Static permission constants live in `AliArshadPro.ApplicationManager.Identity/Permissions/`. The mapping from permission name to constant is in `AliArshadPro.ApplicationManager.Identity/PermissionRules.cs`.

**Transactional Command Handlers (Rollback Mechanism)**: Create/Update/Delete command handlers that touch multiple resources should extend `BaseTransactionalCommandHandler<TCommand, TResponse>` instead of `IRequestHandler`. This base class wraps execution in a DB transaction and exposes an `IRollbackContext` for registering compensating actions. Use `RollbackOperations` factory methods for common scenarios (entity creation/update/deletion). See `Api/Documentation/RollbackMechanism.md` for detailed usage. Role handlers (`CreateRoleCommandWithRollbackHandler`, etc.) are live examples.

**Object Mapping**: Uses **Mapperly** (source-generator, compile-time). Mappers are partial classes annotated with `[Mapper]` in `AliArshadPro.ApplicationManager.Application/Mappings/`. When adding a new entity, add a corresponding `*Mapper.cs` there. Audit fields (`CreatedDate`, `CreatedBy`, `ModifiedDate`, `ModifiedBy`) are explicitly excluded via `[MapperIgnoreSource]`/`[MapperIgnoreTarget]`.

**Central Package Management**: All NuGet package versions are centralized in `Directory.Packages.props` at the repo root (`ManagePackageVersionsCentrally=true`). When adding a package to a `.csproj`, omit the `Version` attribute — set it only in `Directory.Packages.props`.

### Frontend Structure (`AliArshadPro.ApplicationManager.Web/`)

Angular 21 Nx monorepo with `bun` as the package manager. The Nx app is named **`manager-web`** (not the directory prefix). The e2e app is `manager-web-e2e`. App lives in `apps/manager-web/src/app/` with three layers:

- `core/` — framework-agnostic domain models, abstract repository interfaces, and use cases
- `data/` — REST implementations of repositories (each domain has `*-rest.apiUrl.ts`, `*-rest.entity.ts`, `*.rest-repository-mapper.ts`, `*-rest-request.mapper.ts`, `*.rest-repository.ts`)
- `presentation/` — components, routes, guards, NGXS state

State management: NGXS (only the `global` slice is persisted to `localStorage`). UI: PrimeNG (Aura preset) + Tailwind CSS. Tests: Vitest (not Jest). SSR via `@angular/ssr`. API URL is read from the `NX_API_TARGET` environment variable.

See `AliArshadPro.ApplicationManager.Web/ARCHITECTURE.md` for full frontend architecture: feature-state `operationId` pattern, HTTP interceptor chain, lazy state loading, routing/permission guards (`requiredPermission` / `requiredPermissionsAll` / `requiredPermissionsAny`), and `HasPermissionDirective` usage.

### Blazor frontend (`AliArshadPro.ApplicationManager.Blazor/`)

A WebAssembly Blazor app currently containing only template scaffolding (Home/Counter/Weather/NotFound). It is included in the AppHost orchestration as `manager-blazor` (see below). Treat it as an in-progress alternative frontend, not the primary UI.

### Aspire Orchestration (`AliArshadPro.ApplicationManager.AppHost/`)

`AppHost/Program.cs` orchestrates: Redis (with RedisInsight) → Seq → PostgreSQL (with PgAdmin on host port 5050) → `manager-main-api` → `manager-migrations` → `manager-api-gateway` → `manager-blazor`. The Aspire database resource name is **`managerdb`**, which is also the connection string name used by both `Api` and `ApiGateway` (`builder.AddNpgsqlDataSource("managerdb")`).

The Angular `manager-web` block is **currently commented out** in `AppHost/Program.cs`. To run the Angular app under Aspire, uncomment that block; otherwise run the frontend separately (see Development Commands).

Aspire-generated project references use underscore-separated type names: `Projects.AliArshadPro_ApplicationManager_Api`, `Projects.AliArshadPro_ApplicationManager_ApiGateway`, etc.

**`AliArshadPro.ApplicationManager.ServiceDefaults/`**: Shared Aspire service defaults (OpenTelemetry traces/metrics, health checks, service discovery, standard HTTP resilience). Referenced by all service projects; call `builder.AddServiceDefaults()` in any new service.

**Local infrastructure without Aspire**: `docker-compose-local.yml` at the repo root runs PostgreSQL (5432), Redis (6379), and Seq (5341:80) in Docker — useful when running backend services directly without Aspire orchestration. Its passwords come from a git-ignored root `.env` (copy `.env.example`).

## Development Commands

### Run Everything (Recommended)
```bash
dotnet run --project AliArshadPro.ApplicationManager.AppHost
```

### Backend Only
```bash
# Build solution (note: .slnx format, not .sln)
dotnet build AliArshadPro.ApplicationManager.slnx

# Run API (backend)
dotnet run --project Api/Presentation/AliArshadPro.ApplicationManager.Api

# Run Gateway
dotnet run --project AliArshadPro.ApplicationManager.ApiGateway/AliArshadPro.ApplicationManager.ApiGateway.csproj
```

### Database Migrations

The design-time `ApplicationDbContextFactory` reads the connection string from the `ConnectionStrings__managerdb` environment variable. `migrations add` works without it; `database update` needs it (e.g. copy the `managerdb` connection string from the Aspire dashboard).
```bash
# Add migration (startup project is the Api)
dotnet ef migrations add "MigrationName" \
  --project Api/Infrastructure/AliArshadPro.ApplicationManager.Persistence/AliArshadPro.ApplicationManager.Persistence.csproj \
  --startup-project Api/Presentation/AliArshadPro.ApplicationManager.Api/AliArshadPro.ApplicationManager.Api.csproj

# Update database
dotnet ef database update \
  --project Api/Infrastructure/AliArshadPro.ApplicationManager.Persistence/AliArshadPro.ApplicationManager.Persistence.csproj \
  --startup-project Api/Presentation/AliArshadPro.ApplicationManager.Api/AliArshadPro.ApplicationManager.Api.csproj

# For ApiGateway startup context (YARP config persistence)
dotnet ef migrations add "MigrationName" \
  -p Api/Infrastructure/AliArshadPro.ApplicationManager.Persistence \
  -s AliArshadPro.ApplicationManager.ApiGateway
```

### Backend Tests
```bash
# Run all tests under Api/Tests (directory-based discovery)
dotnet test Api/Tests

# Run a specific test project
dotnet test Api/Tests/AliArshadPro.ApplicationManager.Application.UnitTests

# Run with coverage (uses coverage.runsettings at repo root)
dotnet test Api/Tests --settings coverage.runsettings

# Run a single test by name
dotnet test Api/Tests/AliArshadPro.ApplicationManager.Application.UnitTests \
  --filter "FullyQualifiedName~TestClassName.MethodName"
```

Test projects follow the `ClassNameTests` naming convention with arrange/act/assert. Shared test infrastructure is in `Api/Tests/AliArshadPro.ApplicationManager.Testing` — provides `TestDbContextFactory` (SQLite in-memory via `SqliteConnection`) and `TestAuthHandler` for faking authenticated users in integration tests.

Several test projects exist on disk but are **not** registered in `AliArshadPro.ApplicationManager.slnx` (so they won't build/test via the solution): `EmailIntegration.UnitTests`, `SmsGatewayIntegration.UnitTests`, `MigrationService.SmokeTests` (under `Api/Tests/`), plus `AliArshadPro.ApplicationManager.AppHost.UnitTests` and `AliArshadPro.ApplicationManager.ServiceDefaults.UnitTests` at the repo root.

### Frontend
```bash
cd AliArshadPro.ApplicationManager.Web

# Install dependencies
bun install

# Dev server
bun run dev          # Windows: uses %PORT% (default 4200)
bun run dev:default  # Unix: port 4200

# Build / test / lint / e2e — prefix nx with the workspace package manager
pnpm nx build manager-web
pnpm nx test manager-web                 # Vitest
pnpm nx test manager-web --testFile=path/to/file.spec.ts
pnpm nx lint manager-web
pnpm nx e2e manager-web-e2e              # Cypress
```

## CI/CD

There is no CI pipeline and nothing is deployed. `aspirate` output (`aspirate-output/`, `aspirate.json`, `aspirate-state.json`, Aspire manifests) is generated and git-ignored: never commit it, it contains registry details and passwords.

## Coding Style

- **C#**: 4-space indent, UTF-8, `PascalCase` for types/methods, `camelCase` for locals/parameters. Run `dotnet format` when in doubt.
- **TypeScript/HTML/SCSS**: follow Angular defaults; run `pnpm nx lint manager-web`.
- **Admin endpoints** (`/admin/proxy/*`) require `Admin` role — restrict exposure in non-dev environments.

## Key Configuration

- **Connection string name**: `managerdb` (used in both `AliArshadPro.ApplicationManager.Api` and `AliArshadPro.ApplicationManager.ApiGateway`)
- **Secrets**: base `appsettings.json` files keep secrets empty; local values live in `appsettings.Development.json`, other environments must supply them (env vars / user secrets). Missing secrets fail at startup or on first use, there are no hard-coded fallbacks.
- **JWT keys**: `JwtOptions:SigningKey` / `JwtOptions:EncryptionKey` (Api); mirrored as `Identity:SigningKey` / `Identity:EncryptionKey` (ApiGateway). Values must match.
- **Internal signature secret**: `Internal:SignatureSecret` (ApiGateway) and `Gateway:SignatureSecret` (Api). Values must match. The same `GatewayIdentitySignature` is used both ways: gateway → backend for identity headers, and Api → gateway `POST /api/v1/proxy/refresh` (signed with no identity headers; the endpoint accepts it only from anonymous callers, authenticated callers must be Admin).
- **Gateway URL (issuer)**: `JwtOptions:Issuer` — must match the gateway's public URL since OpenIddict's issuer is set to the gateway address
- **Permission verification config**: `PermissionVerification` section in `AliArshadPro.ApplicationManager.ApiGateway/appsettings.json` (enabled; only mapped endpoints are enforced)
- **API docs**: Scalar UI at `/scalar/v1` on both services (purple theme)
- **OAuth (frontend)**: `NX_CLIENT_ID` and `NX_CLIENT_SECRET` env vars (see `apps/manager-web/.env.example`) used by the Angular app to call `/connect/token`; the secret must match `SeedClient:ClientSecret`, which the MigrationService uses to seed the `manager-web` client
- **Seed admin**: the MigrationService creates the `admin` user (if missing) with `SeedAdmin:Password`; other environments must supply it

## Adding a New Feature (Typical Pattern)

1. Add entity to `AliArshadPro.ApplicationManager.Domain/Entities/`
2. Add EF configuration in `AliArshadPro.ApplicationManager.Persistence/Configurations/`
3. Add migration (see Database Migrations above)
4. Add Commands/Queries/DTOs/Validators under the relevant module in `AliArshadPro.ApplicationManager.Application/` and a Mapperly `*Mapper.cs` in `Application/Mappings/`
5. Add controller in `AliArshadPro.ApplicationManager.Api/Controllers/`
6. Add permission constants to `AliArshadPro.ApplicationManager.Identity/Permissions/` and register in `PermissionRules.cs`
7. After proxy config changes: trigger gateway refresh via `POST /api/v1/proxy/refresh`
8. For frontend wiring, follow the clean-architecture sequence in `AliArshadPro.ApplicationManager.Web/ARCHITECTURE.md`: domain model → repository interface → use case → REST repository + mapper → `DataModule` binding → NGXS state → component → route with `requiredPermission`.
