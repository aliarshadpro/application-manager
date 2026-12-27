namespace AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

/// <summary>
/// Base interface for transactional operations with rollback context
/// </summary>
public interface ITransactionalOperation
{
    /// <summary>
    /// Executes the operation within a rollback context
    /// </summary>
    /// <param name="rollbackContext">The rollback context for registering rollback operations</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the operation</returns>
    Task ExecuteWithRollbackAsync(IRollbackContext rollbackContext, CancellationToken cancellationToken = default);
}