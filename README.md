# Application Manager

Role-based access control (RBAC) manager for multi-tenant applications. It manages users, roles, permissions,
tenants, applications and services, subscription plans, and dynamic YARP proxy routes.

- **Backend**: .NET 10, ASP.NET Core, EF Core (PostgreSQL), OpenIddict, Cortex.Mediator, Mapperly
- **Gateway**: YARP reverse proxy that validates JWTs and forwards signed identity headers to the backend
- **Frontend**: Angular 21 (Nx, NGXS, PrimeNG, Tailwind CSS)
- **Orchestration**: .NET Aspire (PostgreSQL, Redis, Seq)

## Getting started

Requirements: .NET 10 SDK, Docker, and [bun](https://bun.sh) for the frontend.

```bash
# Backend, gateway, database, Redis and Seq
dotnet run --project AliArshadPro.ApplicationManager.AppHost

# Frontend
cd AliArshadPro.ApplicationManager.Web
cp apps/manager-web/.env.example apps/manager-web/.env   # then fill in the values
bun install
bun run dev
```

Local secrets live in the `appsettings.Development.json` files. Base `appsettings.json` files keep secrets empty,
and other environments must supply them (environment variables or user secrets). The migration service seeds an
`admin` user with the password from `SeedAdmin:Password`.

```bash
dotnet test Api/Tests
```

See [ARCHITECTURE.md](ARCHITECTURE.md) for the architecture, configuration and conventions.

## License

[MIT](LICENSE)
