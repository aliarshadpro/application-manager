# Grouped Permission Multiselect Component

This component provides a grouped multiselect dropdown for permissions organized by Application > Service hierarchy using a dedicated API endpoint.

## Usage

```html
<app-grouped-permission-multiselect
  [control]="formControl"
  placeholder="Select permissions for this role"
  [disabled]="false"
  [showToggleAll]="true"
  [maxSelectedLabels]="3"
></app-grouped-permission-multiselect>
```

## Data Flow

The component uses the **dedicated grouped permissions API** instead of loading full applications:

1. **Component Init** → `GetGroupedPermissionsLookup` action
2. **State Management** → `LookupState.getGroupedPermissionsLookup()`  
3. **API Call** → `GET /api/v1/lookups/permissions/grouped`
4. **Backend Handler** → `GetGroupedPermissionsLookupQueryHandler`
5. **Database Query** → Efficiently loads Applications → Services → Permissions
6. **Response Transformation** → snake_case API → camelCase domain models
7. **UI Display** → Grouped multiselect with proper hierarchy

## API Structure

### Backend Endpoint
```
GET /api/v1/lookups/permissions/grouped
```

### Response Format (snake_case):
```json
{
  "successful": true,
  "result": [
    {
      "application_id": "app-1",
      "application_name": "User Management System",
      "services": [
        {
          "service_id": "svc-1", 
          "service_name": "User Service",
          "permissions": [
            {
              "id": "perm-1",
              "name": "Create User",
              "value": "user.create",
              "api_endpoint": "/api/users",
              "http_verb": 1,
              "is_active": true
            }
          ]
        }
      ]
    }
  ]
}
```

### Domain Models (camelCase):
```typescript
interface GroupedPermissionsLookup {
  applicationId: string;
  applicationName: string;
  services: ServicePermissionsLookup[];
}

interface ServicePermissionsLookup {
  serviceId: string;
  serviceName: string; 
  permissions: PermissionLookup[];
}

interface PermissionLookup {
  id: string;
  name: string;
  value: string;
  apiEndpoint: string;
  httpVerb: number;
  isActive: boolean;
}
```

### Component Display Structure:
```
🔸 User Management System › User Service
  ☐ Create User (user.create)  
  ☐ Update User (user.update)
  ☐ Delete User (user.delete)

🔸 User Management System › Role Service
  ☐ View Roles (role.view)
  ☐ Create Role (role.create)

🔸 Inventory Management › Product Service  
  ☐ View Products (product.view)
  ☐ Manage Inventory (product.manage)
```

## Architecture Benefits

1. **Performance**: Single API call loads all grouped permissions efficiently
2. **Optimization**: Backend query includes only necessary data with filtering
3. **Caching**: State management provides caching and loading states
4. **Type Safety**: Full TypeScript support with proper transformations
5. **Clean Separation**: API contract (snake_case) vs domain models (camelCase)
6. **Scalability**: Handles large permission sets with proper grouping

## Backend Implementation

The backend uses Entity Framework with optimized queries:

```csharp
var groupedPermissions = await _context.Applications
    .Where(app => app.IsActive && !app.IsDeleted)
    .Include(app => app.Services.Where(svc => svc.IsActive && !svc.IsDeleted))
    .ThenInclude(svc => svc.Permissions.Where(perm => perm.IsActive && !perm.IsDeleted))
    .Select(app => new GroupedPermissionsLookupDto { ... })
    .Where(app => app.Services.Any()) // Only apps with services that have permissions
    .OrderBy(app => app.ApplicationName)
    .ToListAsync(cancellationToken);
```

## Props

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `control` | `FormControl<string[]>` | Required | Reactive form control for selected permission IDs |
| `placeholder` | `string` | `'Select permissions'` | Placeholder text |
| `disabled` | `boolean` | `false` | Whether the multiselect is disabled |
| `showToggleAll` | `boolean` | `true` | Show "Toggle All" checkbox |
| `maxSelectedLabels` | `number` | `3` | Max selected items before showing count |

## Integration with Role Forms

The component integrates seamlessly with the role creation/update forms:

```typescript
// In create-update-role.component.ts
ngOnInit() {
  this.createUpdateRoleForm.set(
    this.fb.group({
      name: ['', [Validators.required]],
      permissionIds: [[], []], // Selected permission IDs
    })
  );
}
```

```html
<!-- In create-update-role.component.html -->
<app-grouped-permission-multiselect
  [control]="createUpdateRoleForm()?.get('permissionIds')!"
  placeholder="Select permissions for this role"
  [disabled]="selector.loading()"
></app-grouped-permission-multiselect>
```