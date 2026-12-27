namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public class OpenApiDocumentFetcher : IOpenApiDocumentFetcher
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<OpenApiDocumentFetcher> _logger;

    public OpenApiDocumentFetcher(IHttpClientFactory httpClientFactory, ILogger<OpenApiDocumentFetcher> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<OpenApiDocument?> FetchDocumentAsync(
        string baseUrl,
        string? prefixPath,
        string? metadataPath,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Build the full URL to the OpenAPI document
            // Default to /openapi/v1.json if no path specified
            var openApiPath = !string.IsNullOrWhiteSpace(metadataPath)
                ? metadataPath
                : "/openapi/v1.json";

            var fullUrl = $"{baseUrl.TrimEnd('/')}{openApiPath}";

            _logger.LogInformation("Fetching OpenAPI document from {Url}", fullUrl);

            var (openApiDocument, openApiDiagnostic) = await OpenApiDocument.LoadAsync(url: fullUrl, token: cancellationToken);


            if (openApiDiagnostic == null || openApiDocument == null)
            {
                _logger.LogWarning("OpenAPI document from {Url} could not be parsed", fullUrl);
                return null;
            }

            if (openApiDiagnostic.Errors.Count > 0)
            {
                _logger.LogWarning("OpenAPI document from {Url} has errors: {Errors}",
                    fullUrl, string.Join(", ", openApiDiagnostic.Errors.Select(e => e.Message)));
            }

            _logger.LogInformation("Successfully fetched OpenAPI document from {Url} with {PathCount} paths",
                fullUrl, openApiDocument.Paths?.Count ?? 0);

            return openApiDocument;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching OpenAPI document from {BaseUrl}: {Message}", baseUrl, ex.Message);
            return null;
        }
    }
}
