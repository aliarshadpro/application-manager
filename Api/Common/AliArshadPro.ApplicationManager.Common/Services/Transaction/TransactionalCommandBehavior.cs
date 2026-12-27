using System.Transactions;
using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;
using AliArshadPro.ApplicationManager.Common.Models.Responses;
using Microsoft.Extensions.DependencyInjection;

namespace AliArshadPro.ApplicationManager.Common.Services.Transaction;

/// <summary>
/// Pipeline behavior that provides transactional execution with rollback support for command handlers
/// </summary>
/// <typeparam name="TRequest">The request type</typeparam>
/// <typeparam name="TResponse">The response type</typeparam>
public class TransactionalCommandBehavior<TRequest, TResponse>(
    ITransactionService transactionService,
    IServiceProvider serviceProvider,
    ILogger<TransactionalCommandBehavior<TRequest, TResponse>> logger,
    ILoggerFactory loggerFactory)
    : ICommandPipelineBehavior<TRequest, TResponse>
    where TRequest : ICommand<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, CommandHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Only apply transactional behavior to command handlers that implement ITransactionalCommandHandler
        var transactionalHandler = serviceProvider.GetService<ITransactionalCommandHandler<TRequest, TResponse>>();
        if (transactionalHandler == null)
        {
            return await next();
        }

        var requestName = typeof(TRequest).Name;
        logger.LogInformation("Starting transactional execution for {RequestName}", requestName);

        using var rollbackContext = new RollbackContext(loggerFactory.CreateLogger<RollbackContext>());
        
        try
        {
            using var transactionScope = transactionService.CreateAsyncTransactionScope(IsolationLevel.ReadCommitted);
            
            logger.LogDebug("Transaction scope created for {RequestName}", requestName);

            // Execute the command handler
            var response = await next();

            // Check if the response indicates failure
            if (IsFailureResponse(response))
            {
                logger.LogWarning("Command {RequestName} returned failure response, executing rollback", requestName);
                await rollbackContext.ExecuteRollbackAsync(cancellationToken);
                return response; // Return the failure response without completing the transaction
            }

            // Complete the transaction scope
            transactionScope.Complete();
            logger.LogInformation("Transaction completed successfully for {RequestName}", requestName);

            return response;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error executing transactional command {RequestName}, executing rollback", requestName);
            
            try
            {
                await rollbackContext.ExecuteRollbackAsync(cancellationToken);
            }
            catch (Exception rollbackEx)
            {
                logger.LogError(rollbackEx, "Rollback failed for command {RequestName}", requestName);
                throw new AggregateException("Command execution failed and rollback also failed", ex, rollbackEx);
            }

            throw;
        }
    }

    private static bool IsFailureResponse(TResponse response)
    {
        // Check if response indicates failure - adapt based on your response types
        return response switch
        {
            Response r => !r.IsSuccess,
            Response<object> r => !r.IsSuccess,
            null => true,
            _ => false
        };
    }
}
