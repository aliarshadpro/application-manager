# Permission Verification Middleware

Runs in the API Gateway after `TokenToHeaderMiddleware`, before requests are proxied:

```
SelectiveAuthenticationMiddleware → TokenToHeaderMiddleware → PermissionVerificationMiddleware → YARP
```

## What it enforces

Only permissions that are **mapped to an endpoint** in the database: an active `Permission` row with a non-empty
`ApiEndpoint` and an `HttpVerb`. For a request with that verb whose path matches the endpoint, the caller must
hold that permission (from the `permission`, `permissions` or `permissions_list` claims), otherwise the gateway
returns 403. Unauthenticated callers hold no permissions, so they are rejected on mapped endpoints too.

Requests with no mapping pass through. The manager API's own seeded permissions have no endpoint mapping; it
enforces them itself with `[Authorize(Policy = ...)]`. Mappings are meant for other services proxied through
the gateway, or to add a gateway-level check in front of any route.

## Mapping an endpoint

- `ApiEndpoint` is the path **as the gateway receives it**, including the route prefix (e.g.
  `/manager/api/v1/users/{id}`), not the path after YARP removes the prefix.
- `{name}` placeholders match exactly one path segment. Matching is case-insensitive, and trailing slashes
  are ignored. An exact match wins over a placeholder match.
- A mapping covers one verb: mapping `GET /x` leaves `POST /x` unchecked unless it is mapped too.
- Query strings are not part of the match.

## Configuration (`PermissionVerification` section)

| Option | Default | Description |
|--------|---------|-------------|
| `Enabled` | true | Turns the middleware on or off |
| `CacheDurationMinutes` | 5 | How long the mappings per verb are cached; new or changed mappings apply after this |
| `StrictMode` | false | Deny authenticated requests to endpoints that have no mapping |
| `LogPermissionAttempts` | true | Debug-log granted requests (denials are always logged as warnings) |
| `AdditionalPublicPaths` | [] | Path prefixes (whole segments) that skip the check |

CORS preflight (`OPTIONS`) requests always skip the check. If the mappings can't be loaded (e.g. database
error), the request is denied.

## 403 response

```json
{
  "error": "Forbidden",
  "message": "Permission 'Permissions.Widget.View' is required for this operation",
  "timestamp": "2026-01-01T12:00:00Z",
  "path": "/widgets/api/v1/widgets/5",
  "method": "GET"
}
```
