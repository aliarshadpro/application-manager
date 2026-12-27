using AliArshadPro.ApplicationManager.Application.Roles.Commands;
using AliArshadPro.ApplicationManager.Application.Roles.Dto;
using AliArshadPro.ApplicationManager.Common.Extensions;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Extensions;

/// <summary>
/// Extension methods for registering rollback-enabled command handlers
/// </summary>
public static class RollbackServiceRegistration
{
    /// <summary>
    /// Registers all rollback-enabled command handlers
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddRollbackCommandHandlers(this IServiceCollection services)
    {
        // Register transaction services
        services.AddTransactionServices();

        // Register role command handlers with rollback support
        services.AddTransactionalCommandHandler<CreateRoleCommandWithRollback, Response, CreateRoleCommandWithRollbackHandler>();
        services.AddTransactionalCommandHandler<UpdateRoleCommandWithRollback, Response<RoleDto>, UpdateRoleCommandWithRollbackHandler>();
        services.AddTransactionalCommandHandler<DeleteRoleCommandWithRollback, Response, DeleteRoleCommandWithRollbackHandler>();

        // TODO: Add other entity command handlers (Users, Tenants, Applications, etc.)
        // services.AddTransactionalCommandHandler<CreateUserCommandWithRollback, Response, CreateUserCommandWithRollbackHandler>();
        // services.AddTransactionalCommandHandler<UpdateUserCommandWithRollback, Response<UserDto>, UpdateUserCommandWithRollbackHandler>();
        // services.AddTransactionalCommandHandler<DeleteUserCommandWithRollback, Response, DeleteUserCommandWithRollbackHandler>();

        return services;
    }

    /// <summary>
    /// Registers transaction services and pipeline behaviors
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddTransactionPipeline(this IServiceCollection services)
    {
        // This will be automatically registered by AddTransactionServices()
        // but including it here for clarity
        services.AddTransactionServices();

        return services;
    }
}