namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public interface IOpenApiDocumentFetcher
{
    Task<OpenApiDocument?> FetchDocumentAsync(string baseUrl, string? prefixPath, string? metadataPath, CancellationToken cancellationToken = default);
}
