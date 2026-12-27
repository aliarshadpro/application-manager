using AliArshadPro.ApplicationManager.ApiGateway.Services;
using AliArshadPro.ApplicationManager.ApiGateway.Utilities;
using Microsoft.AspNetCore.OpenApi;

namespace AliArshadPro.ApplicationManager.ApiGateway.Transformers;

/// <summary>
/// Replaces the Gateway's OpenAPI document with an aggregated document
/// containing all backend service endpoints.
/// </summary>
public class AggregatedDocumentTransformer : IOpenApiDocumentTransformer
{
    private readonly IOpenApiAggregationService _aggregationService;

    public AggregatedDocumentTransformer(IOpenApiAggregationService aggregationService)
    {
        _aggregationService = aggregationService;
    }

    public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        if (OpenApiGenerationDetector.IsGenerating())
        {
            return;
        }

        // Get the aggregated document from backend services
        var aggregatedDocument = await _aggregationService.GetAggregatedDocumentAsync(cancellationToken);

        // Replace the entire document with the aggregated one
        document.Info = aggregatedDocument.Info;
        document.Servers = aggregatedDocument.Servers;
        document.Paths = aggregatedDocument.Paths;
        document.Components = aggregatedDocument.Components;
        document.Tags = aggregatedDocument.Tags;
        document.ExternalDocs = aggregatedDocument.ExternalDocs;
    }
}
