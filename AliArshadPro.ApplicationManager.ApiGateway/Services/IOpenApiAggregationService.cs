namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public interface IOpenApiAggregationService
{
    Task<OpenApiDocument> GetAggregatedDocumentAsync(CancellationToken cancellationToken = default);
    Task RefreshAsync(CancellationToken cancellationToken = default);
}
