using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

namespace AliArshadPro.ApplicationManager.Common.Services.Transaction;

/// <summary>
/// Rollback operation for entity deletion
/// </summary>
internal class EntityDeletionRollbackOperation<TEntity> : IRollbackOperation
    where TEntity : class
{
    private readonly DbContext _context;
    private readonly TEntity _entity;

    public EntityDeletionRollbackOperation(DbContext context, TEntity entity, string entityName)
    {
        _context = context;
        _entity = entity;
        Description = $"Restore deleted {entityName}";
        Priority = 10;
    }

    public string Description { get; }
    public int Priority { get; }

    public async Task ExecuteRollbackAsync(CancellationToken cancellationToken = default)
    {
        _context.Set<TEntity>().Add(_entity);
        await _context.SaveChangesAsync(cancellationToken);
    }
}