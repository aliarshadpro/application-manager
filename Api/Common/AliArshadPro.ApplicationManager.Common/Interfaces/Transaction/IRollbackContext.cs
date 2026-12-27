namespace AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

/// <summary>
/// Context for managing rollback operations during a transaction
/// </summary>
public interface IRollbackContext
{
    /// <summary>
    /// Registers a rollback operation to be executed if the transaction fails
    /// </summary>
    /// <param name="rollbackOperation">The rollback operation to register</param>
    void RegisterRollbackOperation(IRollbackOperation rollbackOperation);

    /// <summary>
    /// Registers a simple rollback action with a description
    /// </summary>
    /// <param name="rollbackAction">The action to execute on rollback</param>
    /// <param name="description">Description of the rollback action</param>
    /// <param name="priority">Priority for rollback execution order</param>
    void RegisterRollbackAction(Func<CancellationToken, Task> rollbackAction, string description, int priority = 0);

    /// <summary>
    /// Executes all registered rollback operations in priority order
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the rollback execution</returns>
    Task ExecuteRollbackAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all registered rollback operations
    /// </summary>
    void ClearRollbackOperations();

    /// <summary>
    /// Gets the count of registered rollback operations
    /// </summary>
    int RollbackOperationsCount { get; }
}