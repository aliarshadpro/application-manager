namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public interface IOpenApiDocumentMerger
{
    OpenApiDocument MergeDocuments(IEnumerable<OpenApiDocumentWithMetadata> documents);
}

public record OpenApiDocumentWithMetadata(
    OpenApiDocument Document,
    string ServiceName,
    string? PrefixPath);
