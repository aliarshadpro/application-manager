using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

namespace AliArshadPro.ApplicationManager.Common.Services.Transaction;

/// <summary>
/// Implementation of rollback context for managing rollback operations
/// </summary>
public class RollbackContext : IRollbackContext, IDisposable
{
    private readonly List<IRollbackOperation> _rollbackOperations = [];
    private readonly ILogger<RollbackContext> _logger;

    public RollbackContext(ILogger<RollbackContext> logger)
    {
        _logger = logger;
    }

    public int RollbackOperationsCount => _rollbackOperations.Count;

    public void RegisterRollbackOperation(IRollbackOperation rollbackOperation)
    {
        if (rollbackOperation == null)
            throw new ArgumentNullException(nameof(rollbackOperation));

        _rollbackOperations.Add(rollbackOperation);
        _logger.LogDebug("Registered rollback operation: {Description} with priority {Priority}",
            rollbackOperation.Description, rollbackOperation.Priority);
    }

    public void RegisterRollbackAction(Func<CancellationToken, Task> rollbackAction, string description, int priority = 0)
    {
        if (rollbackAction == null)
            throw new ArgumentNullException(nameof(rollbackAction));

        var rollbackOperation = new DelegateRollbackOperation(rollbackAction, description, priority);
        RegisterRollbackOperation(rollbackOperation);
    }

    public async Task ExecuteRollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_rollbackOperations.Count == 0)
        {
            _logger.LogInformation("No rollback operations to execute");
            return;
        }

        _logger.LogWarning("Executing {Count} rollback operations", _rollbackOperations.Count);

        // Execute rollback operations in reverse order (highest priority first)
        var orderedOperations = _rollbackOperations
            .OrderByDescending(op => op.Priority)
            .ToList();

        var exceptions = new List<Exception>();

        foreach (var operation in orderedOperations)
        {
            try
            {
                _logger.LogInformation("Executing rollback operation: {Description}", operation.Description);
                await operation.ExecuteRollbackAsync(cancellationToken);
                _logger.LogInformation("Successfully executed rollback operation: {Description}", operation.Description);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to execute rollback operation: {Description}", operation.Description);
                exceptions.Add(ex);
            }
        }

        if (exceptions.Count > 0)
        {
            _logger.LogError("Failed to execute {Count} rollback operations", exceptions.Count);
            throw new AggregateException("One or more rollback operations failed", exceptions);
        }

        _logger.LogInformation("Successfully executed all {Count} rollback operations", _rollbackOperations.Count);
    }

    public void ClearRollbackOperations()
    {
        var count = _rollbackOperations.Count;
        _rollbackOperations.Clear();
        _logger.LogDebug("Cleared {Count} rollback operations", count);
    }

    public void Dispose()
    {
        ClearRollbackOperations();
    }

    /// <summary>
    /// Internal implementation of IRollbackOperation using a delegate
    /// </summary>
    private class DelegateRollbackOperation : IRollbackOperation
    {
        private readonly Func<CancellationToken, Task> _rollbackAction;

        public DelegateRollbackOperation(Func<CancellationToken, Task> rollbackAction, string description, int priority)
        {
            _rollbackAction = rollbackAction ?? throw new ArgumentNullException(nameof(rollbackAction));
            Description = description ?? throw new ArgumentNullException(nameof(description));
            Priority = priority;
        }

        public string Description { get; }
        public int Priority { get; }

        public Task ExecuteRollbackAsync(CancellationToken cancellationToken = default)
        {
            return _rollbackAction(cancellationToken);
        }
    }
}