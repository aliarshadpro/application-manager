using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

namespace AliArshadPro.ApplicationManager.Common.Services.Transaction;

/// <summary>
/// Rollback operation for entity creation
/// </summary>
internal class EntityCreationRollbackOperation<TEntity> : IRollbackOperation
    where TEntity : class
{
    private readonly DbContext _context;
    private readonly object _entityId;

    public EntityCreationRollbackOperation(DbContext context, object entityId, string entityName)
    {
        _context = context;
        _entityId = entityId;
        Description = $"Delete created {entityName} with ID {entityId}";
        Priority = 5;
    }

    public string Description { get; }
    public int Priority { get; }

    public async Task ExecuteRollbackAsync(CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<TEntity>().FindAsync(new[] { _entityId }, cancellationToken);
        if (entity != null)
        {
            _context.Set<TEntity>().Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}