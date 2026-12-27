using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Services.Transaction;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Common.Extensions;

/// <summary>
/// Extension methods for registering transaction and rollback services
/// </summary>
public static class TransactionExtensions
{
    /// <summary>
    /// Registers transaction and rollback services in the dependency injection container
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddTransactionServices(this IServiceCollection services)
    {
        // Register rollback context as scoped (per request)
        services.AddScoped<IRollbackContext, RollbackContext>();

        // Register the transactional pipeline behavior
        services.AddTransient(typeof(ICommandPipelineBehavior<,>), typeof(TransactionalCommandBehavior<,>));

        return services;
    }

    /// <summary>
    /// Registers a transactional command handler
    /// </summary>
    /// <typeparam name="TCommand">The command type</typeparam>
    /// <typeparam name="TResponse">The response type</typeparam>
    /// <typeparam name="THandler">The handler type</typeparam>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddTransactionalCommandHandler<TCommand, TResponse, THandler>(this IServiceCollection services)
        where TCommand : class, ICommand<TResponse>
        where THandler : class, ITransactionalCommandHandler<TCommand, TResponse>
    {
        services.AddScoped<ICommandHandler<TCommand, TResponse>, THandler>();
        services.AddScoped<ITransactionalCommandHandler<TCommand, TResponse>, THandler>();
        
        return services;
    }
}