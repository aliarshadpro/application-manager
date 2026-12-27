# Rollback Mechanism Documentation

## Overview

The RBAC AliArshadPro.ApplicationAliArshadPro API now includes a comprehensive rollback mechanism for Create, Update, and Delete operations. This system provides automatic transaction management with the ability to undo changes when operations fail, ensuring data consistency and integrity.

## Architecture Components

### Core Interfaces

1. **IRollbackOperation** - Represents a single rollback operation
2. **IRollbackContext** - Manages collection of rollback operations
3. **ITransactionalCommandHandler** - Marker interface for transactional handlers
4. **ITransactionalOperation** - Base interface for operations requiring rollback

### Implementation Classes

1. **RollbackContext** - Default implementation of rollback context
2. **BaseTransactionalCommandHandler** - Base class for transactional command handlers
3. **TransactionalCommandBehavior** - MediatR pipeline behavior for transaction management
4. **RollbackOperations** - Factory methods for common rollback scenarios

## Usage Patterns

### 1. Basic Command Handler with Rollback

```csharp
public class CreateEntityCommandHandler : BaseTransactionalCommandHandler<CreateEntityCommand, Response>
{
    public CreateEntityCommandHandler(DbContext context, ILogger logger) : base(context, logger) { }

    protected override async Task<Response> ExecuteCommandAsync(
        CreateEntityCommand request, 
        IRollbackContext rollbackContext, 
        CancellationToken cancellationToken)
    {
        // Step 1: Create entity
        var entity = new Entity { Name = request.Name };
        Context.Set<Entity>().Add(entity);
        await Context.SaveChangesAsync(cancellationToken);

        // Step 2: Register rollback for entity creation
        rollbackContext.RegisterRollbackAction(
            async (ct) => {
                var createdEntity = await Context.Set<Entity>().FindAsync(entity.Id);
                if (createdEntity != null)
                {
                    Context.Set<Entity>().Remove(createdEntity);
                    await Context.SaveChangesAsync(ct);
                }
            },
            $"Delete created entity {entity.Name}",
            priority: 10
        );

        // Step 3: Additional operations with their own rollbacks
        // ... more operations

        return Response.Success("Entity created successfully");
    }
}
```

### 2. Complex Multi-Step Operations

```csharp
protected override async Task<Response> ExecuteCommandAsync(
    CreateRoleCommandWithRollback request,
    IRollbackContext rollbackContext,
    CancellationToken cancellationToken)
{
    // Step 1: Create role
    var role = CreateRole(request);
    RegisterRoleCreationRollback(rollbackContext, role);

    // Step 2: Assign permissions
    await AssignPermissions(role, request.PermissionIds);
    RegisterPermissionAssignmentRollback(rollbackContext, role, originalPermissions);

    // Step 3: Update external systems
    await NotifyExternalSystem(role);
    RegisterExternalSystemRollback(rollbackContext, role);

    return Response.Success("Role created with all dependencies");
}
```

### 3. Using Rollback Factory Methods

```csharp
// Entity operations
rollbackContext.RegisterRollbackOperation(
    RollbackOperations.CreateEntityCreationRollback<ApplicationRole>(Context, role.Id, "Role")
);

rollbackContext.RegisterRollbackOperation(
    RollbackOperations.CreateEntityUpdateRollback<ApplicationRole>(Context, originalRole, role.Id, "Role")
);

rollbackContext.RegisterRollbackOperation(
    RollbackOperations.CreateEntityDeletionRollback<ApplicationRole>(Context, deletedRole, "Role")
);

// File operations
rollbackContext.RegisterRollbackOperation(
    RollbackOperations.CreateFileCreationRollback("/path/to/created/file.txt")
);

rollbackContext.RegisterRollbackOperation(
    RollbackOperations.CreateFileDeletionRollback("/path/to/deleted/file.txt", fileContent)
);
```

## Rollback Priority System

Rollback operations execute in priority order (highest first):

- **Priority 10**: Critical operations (restore deleted entities)
- **Priority 7**: Entity updates (restore original state)
- **Priority 5**: Entity creations (delete created entities)
- **Priority 2**: File operations
- **Priority 0**: Default priority

```csharp
// High priority - executes first during rollback
rollbackContext.RegisterRollbackAction(criticalOperation, "Critical rollback", priority: 10);

// Low priority - executes last during rollback
rollbackContext.RegisterRollbackAction(cleanupOperation, "Cleanup rollback", priority: 1);
```

## Transaction Management

### Automatic Transaction Handling

The `BaseTransactionalCommandHandler` automatically manages database transactions:

1. Creates execution strategy for retry logic
2. Begins database transaction with ReadCommitted isolation
3. Executes command logic with rollback context
4. On success: commits transaction
5. On failure: executes rollbacks and rolls back transaction

### Manual Transaction Control

For advanced scenarios, you can override transaction behavior:

```csharp
public class AdvancedCommandHandler : BaseTransactionalCommandHandler<Command, Response>
{
    protected override async Task<Response> ExecuteCommandAsync(
        Command request,
        IRollbackContext rollbackContext,
        CancellationToken cancellationToken)
    {
        // Custom transaction logic here
        using var customTransaction = await Context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);

        try
        {
            // Your operations
            await customTransaction.CommitAsync(cancellationToken);
            return Response.Success();
        }
        catch
        {
            await rollbackContext.ExecuteRollbackAsync(cancellationToken);
            await customTransaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
```

## Error Handling and Logging

### Automatic Error Handling

The rollback system automatically handles:

- **Command execution failures** - triggers rollback and transaction rollback
- **Rollback operation failures** - logs individual failures, aggregates exceptions
- **Transaction failures** - ensures proper cleanup

### Custom Error Handling

```csharp
try
{
    await rollbackContext.ExecuteRollbackAsync(cancellationToken);
}
catch (AggregateException ex)
{
    // Multiple rollback operations failed
    foreach (var innerEx in ex.InnerExceptions)
    {
        Logger.LogError(innerEx, "Rollback operation failed");
    }
    // Handle or rethrow as appropriate
}
```

### Logging Integration

The system provides comprehensive logging:

```csharp
// Automatic logging in BaseTransactionalCommandHandler
Logger.LogInformation("Executing transactional command {CommandName}", commandName);
Logger.LogDebug("Database transaction started for {CommandName}", commandName);
Logger.LogWarning("Command {CommandName} returned failure response, rolling back", commandName);
Logger.LogError(ex, "Error executing command {CommandName}, rolling back", commandName);

// Custom logging in your handlers
Logger.LogInformation("Creating role {RoleName} for tenant {TenantId}", role.Name, tenantId);
Logger.LogDebug("Registering rollback for role creation: {RoleId}", role.Id);
```

## Registration and Configuration

### Service Registration

```csharp
// In Program.cs or Startup.cs
services.AddTransactionServices();
services.AddRollbackCommandHandlers();

// Or manually register specific handlers
services.AddTransactionalCommandHandler<CreateRoleCommand, Response, CreateRoleCommandHandler>();
```

### MediatR Pipeline Registration

```csharp
// Automatically registered by AddTransactionServices()
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionalCommandBehavior<,>));
```

## Best Practices

### 1. Rollback Operation Design

- **Idempotent**: Rollback operations should be safe to execute multiple times
- **Atomic**: Each rollback operation should be self-contained
- **Prioritized**: Use appropriate priorities for correct rollback order

### 2. State Capture

```csharp
// Capture complete state before modifications
var originalEntity = new Entity
{
    Id = entity.Id,
    Name = entity.Name,
    Properties = entity.Properties?.ToList(), // Deep copy collections
    // ... all relevant properties
};

// Register rollback using captured state
rollbackContext.RegisterRollbackAction(
    async (ct) => RestoreEntityState(entity.Id, originalEntity, ct),
    $"Restore entity {entity.Name}",
    priority: 7
);
```

### 3. External System Integration

```csharp
// For operations affecting external systems
rollbackContext.RegisterRollbackAction(
    async (ct) => await _externalService.UndoOperationAsync(operationId, ct),
    $"Undo external operation {operationId}",
    priority: 3
);
```

### 4. File System Operations

```csharp
// Before creating files
var backupContent = File.Exists(filePath) ? await File.ReadAllBytesAsync(filePath) : null;

// After creating/modifying files
if (backupContent != null)
{
    rollbackContext.RegisterRollbackOperation(
        RollbackOperations.CreateFileDeletionRollback(filePath, backupContent)
    );
}
else
{
    rollbackContext.RegisterRollbackOperation(
        RollbackOperations.CreateFileCreationRollback(filePath)
    );
}
```

## Testing Rollback Functionality

### Unit Testing

```csharp
[Fact]
public async Task Handle_OperationFails_ShouldExecuteRollback()
{
    // Arrange
    var handler = new CommandHandler(context, logger);
    var request = new Command();
    
    // Setup failure scenario
    // ...

    // Act
    var result = await handler.Handle(request, CancellationToken.None);

    // Assert
    Assert.False(result.IsSuccess);
    // Verify rollback effects
    // Verify database state restored
    // Verify external systems notified
}
```

### Integration Testing

```csharp
[Fact]
public async Task Integration_ComplexOperationWithRollback()
{
    // Test complete transaction with multiple operations
    // Verify rollback chain executes correctly
    // Verify database consistency maintained
    // Verify external system state consistency
}
```

## Migration from Existing Commands

### 1. Identify Commands to Migrate

- Commands that create/update/delete entities
- Commands with multiple steps
- Commands affecting external systems

### 2. Refactoring Steps

```csharp
// Before
public class OldCommandHandler : IRequestHandler<Command, Response>
{
    public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        // Direct operations
        var entity = CreateEntity();
        await UpdateExternalSystem();
        return Response.Success();
    }
}

// After
public class NewCommandHandler : BaseTransactionalCommandHandler<Command, Response>
{
    protected override async Task<Response> ExecuteCommandAsync(
        Command request, 
        IRollbackContext rollbackContext, 
        CancellationToken cancellationToken)
    {
        // Operations with rollback registration
        var entity = CreateEntity();
        RegisterEntityCreationRollback(rollbackContext, entity);
        
        await UpdateExternalSystem();
        RegisterExternalSystemRollback(rollbackContext);
        
        return Response.Success();
    }
}
```

## Troubleshooting

### Common Issues

1. **Rollback operations fail**: Ensure operations are idempotent and handle missing entities gracefully
2. **Memory usage with large rollback contexts**: Consider breaking large operations into smaller commands
3. **Deadlocks during rollback**: Review transaction isolation levels and operation order

### Debugging

Enable detailed logging to trace rollback execution:

```csharp
// In appsettings.Development.json
{
  "Logging": {
    "LogLevel": {
      "AliArshadPro.ApplicationAliArshadPro.Common.Services.Transaction": "Debug",
      "YourApp.Commands": "Debug"
    }
  }
}
```

## Performance Considerations

- **Rollback Context Overhead**: Minimal memory overhead for rollback registration
- **Transaction Duration**: Keep transactions short to avoid lock contention
- **Rollback Execution**: Only executes on failure, no performance impact on success path
- **Async Operations**: All rollback operations are fully async for better scalability