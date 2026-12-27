# Repository Guidelines

## Project Structure & Module Organization
- `AliArshadPro.ApplicationAliArshadPro.ApiGateway/` – .NET 9 API Gateway (YARP reverse proxy, dynamic config, admin endpoints).
- `Api/Core/` – Domain and Application layers (`AliArshadPro.ApplicationAliArshadPro.Domain`, `AliArshadPro.ApplicationAliArshadPro.Application`).
- `Api/Infrastructure/` – Persistence (`AliArshadPro.ApplicationAliArshadPro.Persistence`) and Identity.
- `Api/Common/` – Shared utilities and configs.
- `AliArshadPro.ApplicationAliArshadPro.Web/` – Angular front-end.
- `AliArshadPro.ApplicationAliArshadPro.ServiceDefaults/` – Service discovery, health, OpenTelemetry defaults.
- `Deployment/`, `AliArshadPro.ApplicationAliArshadPro.AppHost/` – deployment and infrastructure artifacts.
- Tests live under `Api/Tests/`.

## Build, Test, and Development Commands
- Backend build: `dotnet build AliArshadPro.ApplicationAliArshadPro.ApiGateway/AliArshadPro.ApplicationAliArshadPro.ApiGateway.csproj`
- Run gateway: `dotnet run --project AliArshadPro.ApplicationAliArshadPro.ApiGateway/AliArshadPro.ApplicationAliArshadPro.ApiGateway.csproj`
- Run all backend tests: `dotnet test Api/Tests`
- Front-end dev: `cd AliArshadPro.ApplicationAliArshadPro.Web && npm ci && npm start` (or `ng serve` for the `AliArshadPro.ApplicationAliArshadPro-web` app)
- EF migrations (example):
  - Add: `dotnet ef migrations add YarpConfigPersistence -p Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Persistence -s AliArshadPro.ApplicationAliArshadPro.ApiGateway`
  - Update DB: `dotnet ef database update -p Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Persistence -s AliArshadPro.ApplicationAliArshadPro.ApiGateway`

## Coding Style & Naming Conventions
- C#: 4-space indent, UTF-8, PascalCase for types/methods, camelCase for locals/params.
- Prefer small, focused changes; avoid unrelated refactors.
- Keep nullability and existing analyzers consistent. Use `dotnet format` if configured.
- TypeScript/HTML/SCSS: follow Angular defaults; run `npm run lint` if available.

## Testing Guidelines
- Backend: xUnit-style naming (`ClassNameTests`), arrange/act/assert pattern.
- Place tests under matching folders in `Api/Tests`.
- Aim for covering business logic and critical proxy/permissions paths.
- Run `dotnet test` locally before opening a PR.

## Commit & Pull Request Guidelines
- Commits: imperative mood, concise scope (e.g., "Add dynamic YARP provider").
- Reference issues in commit/PR when applicable.
- PRs must include: summary, rationale, testing notes, and screenshots for UI changes.
- Keep diffs minimal; include migration notes when schema changes.

## Security & Configuration Tips
- Do not commit secrets. Use environment variables or user-secrets.
- Admin endpoints (`/admin/proxy/*`) require an Admin role; restrict exposure in non-dev environments.
- Configure downstream addresses via service discovery or persisted DB config; avoid hardcoding IPs.

## Agent-Specific Instructions
- Follow this guide’s structure; only modify relevant files.
- Respect existing code style and folder layout.
- Prefer targeted patches; avoid broad reformatting.
- When adding YARP routes/clusters, update persistence and in-memory providers consistently.
