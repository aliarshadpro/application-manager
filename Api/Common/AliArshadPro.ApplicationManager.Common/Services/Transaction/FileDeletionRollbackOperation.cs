using AliArshadPro.ApplicationManager.Common.Interfaces.Transaction;

namespace AliArshadPro.ApplicationManager.Common.Services.Transaction;

/// <summary>
/// Rollback operation for file deletion
/// </summary>
internal class FileDeletionRollbackOperation : IRollbackOperation
{
    private readonly string _filePath;
    private readonly byte[] _fileContent;

    public FileDeletionRollbackOperation(string filePath, byte[] fileContent)
    {
        _filePath = filePath;
        _fileContent = fileContent;
        Description = $"Restore deleted file {filePath}";
        Priority = 8;
    }

    public string Description { get; }
    public int Priority { get; }

    public async Task ExecuteRollbackAsync(CancellationToken cancellationToken = default)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllBytesAsync(_filePath, _fileContent, cancellationToken);
    }
}