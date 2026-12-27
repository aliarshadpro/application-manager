namespace AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

/// <summary>
/// Represents a rollback operation that can be executed to undo changes
/// </summary>
public interface IRollbackOperation
{
    /// <summary>
    /// Executes the rollback operation
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the rollback operation</returns>
    Task ExecuteRollbackAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Description of what this rollback operation does
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Order in which rollback should be executed (higher values execute first)
    /// </summary>
    int Priority { get; }
}