using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Common.Services.Transaction;

/// <summary>
/// Base class for transactional command handlers with rollback support
/// </summary>
/// <typeparam name="TCommand">The command type</typeparam>
/// <typeparam name="TResponse">The response type</typeparam>
public abstract class BaseTransactionalCommandHandler<TCommand, TResponse>(
    DbContext context,
    ILogger logger,
    ILoggerFactory loggerFactory)
    : ITransactionalCommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    protected readonly DbContext Context = context ?? throw new ArgumentNullException(nameof(context));
    protected readonly ILogger Logger = logger ?? throw new ArgumentNullException(nameof(logger));
    protected readonly ILoggerFactory LoggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));

    public async Task<TResponse> Handle(TCommand request, CancellationToken cancellationToken)
    {
        var commandName = typeof(TCommand).Name;
        Logger.LogInformation("Executing transactional command {CommandName}", commandName);

        using var rollbackContext = new RollbackContext(LoggerFactory.CreateLogger<RollbackContext>());

        var executionStrategy = Context.Database.CreateExecutionStrategy();
        return await executionStrategy.ExecuteAsync(async () =>
        {
            await using var transaction = await Context.Database.BeginTransactionAsync(cancellationToken);
            
            try
            {
                Logger.LogDebug("Database transaction started for {CommandName}", commandName);

                // Execute the command logic with rollback context
                var response = await ExecuteCommandAsync(request, rollbackContext, cancellationToken);

                // Check if the response indicates failure
                if (IsFailureResponse(response))
                {
                    Logger.LogWarning("Command {CommandName} returned failure response, rolling back transaction", commandName);
                    await rollbackContext.ExecuteRollbackAsync(cancellationToken);
                    await transaction.RollbackAsync(cancellationToken);
                    return response;
                }

                // Commit the transaction
                await transaction.CommitAsync(cancellationToken);
                Logger.LogInformation("Transaction committed successfully for {CommandName}", commandName);

                return response;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error executing command {CommandName}, rolling back transaction", commandName);
                
                try
                {
                    await rollbackContext.ExecuteRollbackAsync(cancellationToken);
                    await transaction.RollbackAsync(cancellationToken);
                }
                catch (Exception rollbackEx)
                {
                    Logger.LogError(rollbackEx, "Failed to rollback transaction for {CommandName}", commandName);
                    throw new AggregateException("Command execution failed and rollback also failed", ex, rollbackEx);
                }

                throw;
            }
        });
    }

    /// <summary>
    /// Executes the command logic with access to rollback context
    /// </summary>
    /// <param name="request">The command request</param>
    /// <param name="rollbackContext">The rollback context for registering rollback operations</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The command response</returns>
    protected abstract Task<TResponse> ExecuteCommandAsync(TCommand request, IRollbackContext rollbackContext, CancellationToken cancellationToken);

    /// <summary>
    /// Determines if the response indicates a failure
    /// </summary>
    /// <param name="response">The response to check</param>
    /// <returns>True if the response indicates failure</returns>
    protected virtual bool IsFailureResponse(TResponse response)
    {
        return response switch
        {
            Response r => !r.IsSuccess,
            Response<object> r => !r.IsSuccess,
            null => true,
            _ => false
        };
    }

    /// <summary>
    /// Helper method to register a rollback action for entity deletion
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    /// <param name="rollbackContext">The rollback context</param>
    /// <param name="entity">The entity to restore on rollback</param>
    /// <param name="description">Description of the rollback operation</param>
    protected void RegisterEntityDeletionRollback<TEntity>(IRollbackContext rollbackContext, TEntity entity, string description)
        where TEntity : class
    {
        rollbackContext.RegisterRollbackAction(
            async (ct) =>
            {
                Context.Set<TEntity>().Add(entity);
                await Context.SaveChangesAsync(ct);
            },
            description,
            priority: 10
        );
    }

    /// <summary>
    /// Helper method to register a rollback action for entity creation
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    /// <param name="rollbackContext">The rollback context</param>
    /// <param name="entityId">The ID of the entity to delete on rollback</param>
    /// <param name="description">Description of the rollback operation</param>
    protected void RegisterEntityCreationRollback<TEntity>(IRollbackContext rollbackContext, object entityId, string description)
        where TEntity : class
    {
        rollbackContext.RegisterRollbackAction(
            async (ct) =>
            {
                var entity = await Context.Set<TEntity>().FindAsync(new[] { entityId }, ct);
                if (entity != null)
                {
                    Context.Set<TEntity>().Remove(entity);
                    await Context.SaveChangesAsync(ct);
                }
            },
            description,
            priority: 5
        );
    }

    /// <summary>
    /// Helper method to register a rollback action for entity updates
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    /// <param name="rollbackContext">The rollback context</param>
    /// <param name="originalEntity">The original entity state to restore on rollback</param>
    /// <param name="entityId">The ID of the entity</param>
    /// <param name="description">Description of the rollback operation</param>
    protected void RegisterEntityUpdateRollback<TEntity>(IRollbackContext rollbackContext, TEntity originalEntity, object entityId, string description)
        where TEntity : class
    {
        rollbackContext.RegisterRollbackAction(
            async (ct) =>
            {
                var currentEntity = await Context.Set<TEntity>().FindAsync(new[] { entityId }, ct);
                if (currentEntity != null)
                {
                    Context.Entry(currentEntity).CurrentValues.SetValues(originalEntity);
                    await Context.SaveChangesAsync(ct);
                }
            },
            description,
            priority: 7
        );
    }
}