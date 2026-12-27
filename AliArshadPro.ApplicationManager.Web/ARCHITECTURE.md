# Frontend Architecture

Architecture and conventions for the Angular frontend.

## Overview

Angular 21 Nx monorepo for the RBAC Manager frontend. Uses `bun` as the package manager. The single app (`manager-web`) communicates exclusively with `Manager.ApiGateway` (never directly with `Manager.Api`). The gateway URL is read from the `NX_API_TARGET` environment variable at build time.

## Architecture: Clean Architecture in the Frontend

All code lives in `apps/manager-web/src/app/` with three layers:

- **`core/`** — Framework-agnostic. Domain models (`domain/models/`), abstract repository interfaces (`repositories/`), and use cases (`usecases/`). Use cases implement `UseCase<TParam, TResult>` and inject abstract repository tokens.
- **`data/`** — REST implementations. `DataModule` provides the concrete `*RestRepository` classes bound to the abstract tokens from `core/`. API calls use `prepareRemoteUrl()` which prepends `NX_API_TARGET`. Each domain's REST repository lives in `data/repository/<domain>/<domain>-rest-repository/` and contains five files: `*-rest.apiUrl.ts` (URL constants), `*-rest.entity.ts` (raw HTTP response shape), `*.rest-repository-mapper.ts` (entity → domain model), `*-rest-request.mapper.ts` (domain request → HTTP body), and `*.rest-repository.ts` (concrete `HttpClient` implementation).
- **`presentation/`** — Angular components, NGXS states, guards, and interceptors. States are lazy-loaded via `provideStates([XState])` in route definitions.

**Adding a new feature always follows this sequence:** domain model → repository interface → use case → REST repository + mapper → `DataModule` provider binding → NGXS state → component → route with `requiredPermission` data.

## NGXS State Management

- `GlobalState` and `TenantState` are eagerly loaded (registered in `app.config.ts`).
- `LookupState` is provided on the root layout route (not per-feature), so it is shared across all protected pages.
- All other feature states (`RoleState`, `UserState`, etc.) are lazy-loaded per route via `provideStates([...])` in `presentation.routes.ts`.
- `GlobalState` is persisted to `localStorage` under namespace `manager-web` (contains auth token and user profile). Only `global` slice is persisted.
- `GlobalState` also manages layout state (sidebar open/closed, dark mode toggle) alongside auth state.

### Feature State Pattern (operationId)

Every feature state model carries `operationId: number` (monotonically incrementing), `operationSuccess: boolean | null`, `operationType: OperationType | null`, `loading: boolean`, and `error`. On every CUD action (success **or** failure), the state increments `operationId`. Components must use the `registerOperationSuccessToastEffect()` utility from `presentation/utils/operation-success.effect.ts` instead of watching `operationSuccess` directly — the utility tracks `lastHandledId` to avoid re-triggering on stale state when the component re-renders or the user navigates back.

```ts
registerOperationSuccessToastEffect({
  loading: () => this.loading(),
  operationSuccess: () => this.operationSuccess(),
  operationId: () => this.operationId(),
  messageService: this.messageService,
  toastKey: 'roles-toast',
  successDetail: 'Role saved successfully.',
  onSuccess: () => this.closeDialog(),
});
```

## HTTP Interceptors (applied in order)

1. `defaultInterceptor` — sets `accept: application/json` and `content-type: application/json`.
2. `authTokenInterceptor` — injects `Authorization: Bearer <token>` from `GlobalState.token`; skips `/connect/token`.
3. `tenantInterceptor` — injects `TenantId` header from `TenantState.currentTenant` or `GlobalState.userProfile.tenantId`.
4. `errorInterceptor` — global error handling.

## Routing & Permissions

All protected routes require `authGuard` and `permissionGuard` (applied on the root layout route). Permission strings are set in route `data`:

```ts
data: {
  requiredPermission: 'Permissions.ApplicationTenant.List';
}
// or for multi-permission routes:
data: {
  requiredPermissionsAll: ['A', 'B'];
}
data: {
  requiredPermissionsAny: ['A', 'B'];
}
```

The `permissionGuard` uses `PermissionService` to check against the user's loaded permissions. Route permission strings follow the pattern `Permissions.<Domain>.<Action>`.

For template-level conditional rendering, use the `HasPermissionDirective` from `presentation/utils/permissions/has-permission.directive.ts`:

```html
<button *appHasPermission="'Permissions.ApplicationRole.Create'">Add Role</button>
<!-- multiple permissions -->
<div *appHasPermission="['A', 'B']" [appHasPermissionMode]="'all'">...</div>
```

## Development Commands

All commands should be run from the `Manager.Web/` directory.

```bash
# Install dependencies
bun install

# Dev server (uses NX_API_TARGET env var for API URL)
bun run dev          # Windows: uses %PORT%, default port 4200
bun run dev:default  # Unix: port 4200

# Build
bun run build        # or: pnpm nx build manager-web

# Unit tests (Vitest, not Jest)
pnpm nx test manager-web

# Run a single test file
pnpm nx test manager-web --testFile=path/to/file.spec.ts

# Lint
pnpm nx lint manager-web

# E2E tests (Cypress)
pnpm nx e2e manager-web-e2e
```

Prefix `nx` commands with `pnpm` (e.g. `pnpm nx build`) to use the workspace-local Nx.

## Key Configuration

- **API URL**: Set via `NX_API_TARGET` environment variable. The `prepareRemoteUrl()` helper in `data/utils/helper.functions.ts` prepends this to all API paths.
- **OAuth credentials**: `NX_CLIENT_ID` and `NX_CLIENT_SECRET` are used in `AuthorizeRestRepository` when requesting tokens from `/connect/token`.
- **Theme**: PrimeNG with Aura preset; dark mode toggled by adding `.app-dark` class to the document (managed via `GlobalState.ToggleDarkMode`).
- **SSR**: Enabled via `@angular/ssr` — see `main.server.ts` and `app.config.server.ts`.

<!-- nx configuration start-->
<!-- Leave the start & end comments to automatically receive updates. -->

## General Guidelines for working with Nx

- For navigating/exploring the workspace, invoke the `nx-workspace` skill first - it has patterns for querying projects, targets, and dependencies
- When running tasks (for example build, lint, test, e2e, etc.), always prefer running the task through `nx` (i.e. `nx run`, `nx run-many`, `nx affected`) instead of using the underlying tooling directly
- Prefix nx commands with the workspace's package manager (e.g., `pnpm nx build`, `npm exec nx test`) - avoids using globally installed CLI
- You have access to the Nx MCP server and its tools, use them to help the user
- For Nx plugin best practices, check `node_modules/@nx/<plugin>/PLUGIN.md`. Not all plugins have this file - proceed without it if unavailable.
- NEVER guess CLI flags - always check nx_docs or `--help` first when unsure

## Scaffolding & Generators

- For scaffolding tasks (creating apps, libs, project structure, setup), ALWAYS invoke the `nx-generate` skill FIRST before exploring or calling MCP tools

## When to use nx_docs

- USE for: advanced config options, unfamiliar flags, migration guides, plugin configuration, edge cases
- DON'T USE for: basic generator syntax (`nx g @nx/react:app`), standard commands, things you already know
- The `nx-generate` skill handles generator discovery internally - don't call nx_docs just to look up generator syntax

<!-- nx configuration end-->
