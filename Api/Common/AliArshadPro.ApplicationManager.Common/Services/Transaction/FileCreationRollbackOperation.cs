using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

namespace AliArshadPro.ApplicationManager.Common.Services.Transaction;

/// <summary>
/// Rollback operation for file creation
/// </summary>
internal class FileCreationRollbackOperation : IRollbackOperation
{
    private readonly string _filePath;

    public FileCreationRollbackOperation(string filePath)
    {
        _filePath = filePath;
        Description = $"Delete created file {filePath}";
        Priority = 2;
    }

    public string Description { get; }
    public int Priority { get; }

    public Task ExecuteRollbackAsync(CancellationToken cancellationToken = default)
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
        return Task.CompletedTask;
    }
}