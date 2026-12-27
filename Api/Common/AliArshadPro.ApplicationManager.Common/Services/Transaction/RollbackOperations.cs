using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

namespace AliArshadPro.ApplicationManager.Common.Services.Transaction;

/// <summary>
/// Common rollback operations for entity management
/// </summary>
public static class RollbackOperations
{
    /// <summary>
    /// Creates a rollback operation for entity creation
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    /// <param name="context">The database context</param>
    /// <param name="entityId">The ID of the created entity</param>
    /// <param name="entityName">The name of the entity for logging</param>
    /// <returns>A rollback operation that deletes the created entity</returns>
    public static IRollbackOperation CreateEntityCreationRollback<TEntity>(DbContext context, object entityId, string entityName)
        where TEntity : class
    {
        return new EntityCreationRollbackOperation<TEntity>(context, entityId, entityName);
    }

    /// <summary>
    /// Creates a rollback operation for entity deletion
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    /// <param name="context">The database context</param>
    /// <param name="entity">The deleted entity to restore</param>
    /// <param name="entityName">The name of the entity for logging</param>
    /// <returns>A rollback operation that restores the deleted entity</returns>
    public static IRollbackOperation CreateEntityDeletionRollback<TEntity>(DbContext context, TEntity entity, string entityName)
        where TEntity : class
    {
        return new EntityDeletionRollbackOperation<TEntity>(context, entity, entityName);
    }

    /// <summary>
    /// Creates a rollback operation for entity updates
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    /// <param name="context">The database context</param>
    /// <param name="originalEntity">The original entity state</param>
    /// <param name="entityId">The ID of the updated entity</param>
    /// <param name="entityName">The name of the entity for logging</param>
    /// <returns>A rollback operation that restores the original entity state</returns>
    public static IRollbackOperation CreateEntityUpdateRollback<TEntity>(DbContext context, TEntity originalEntity, object entityId, string entityName)
        where TEntity : class
    {
        return new EntityUpdateRollbackOperation<TEntity>(context, originalEntity, entityId, entityName);
    }

    /// <summary>
    /// Creates a rollback operation for file operations
    /// </summary>
    /// <param name="filePath">The file path to delete</param>
    /// <returns>A rollback operation that deletes the file</returns>
    public static IRollbackOperation CreateFileCreationRollback(string filePath)
    {
        return new FileCreationRollbackOperation(filePath);
    }

    /// <summary>
    /// Creates a rollback operation for file deletion
    /// </summary>
    /// <param name="filePath">The file path to restore</param>
    /// <param name="fileContent">The file content to restore</param>
    /// <returns>A rollback operation that restores the file</returns>
    public static IRollbackOperation CreateFileDeletionRollback(string filePath, byte[] fileContent)
    {
        return new FileDeletionRollbackOperation(filePath, fileContent);
    }
}