using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

namespace AliArshadPro.ApplicationManager.Common.Services.Transaction;

/// <summary>
/// Rollback operation for entity updates
/// </summary>
internal class EntityUpdateRollbackOperation<TEntity> : IRollbackOperation
    where TEntity : class
{
    private readonly DbContext _context;
    private readonly TEntity _originalEntity;
    private readonly object _entityId;

    public EntityUpdateRollbackOperation(DbContext context, TEntity originalEntity, object entityId, string entityName)
    {
        _context = context;
        _originalEntity = originalEntity;
        _entityId = entityId;
        Description = $"Restore original {entityName} with ID {entityId}";
        Priority = 7;
    }

    public string Description { get; }
    public int Priority { get; }

    public async Task ExecuteRollbackAsync(CancellationToken cancellationToken = default)
    {
        var currentEntity = await _context.Set<TEntity>().FindAsync(new[] { _entityId }, cancellationToken);
        if (currentEntity != null)
        {
            _context.Entry(currentEntity).CurrentValues.SetValues(_originalEntity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}