using AliArshadPro.ApplicationManager.Persistence;

namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public class OpenApiAggregationService : IOpenApiAggregationService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOpenApiDocumentFetcher _documentFetcher;
    private readonly IOpenApiDocumentMerger _documentMerger;
    private readonly ILogger<OpenApiAggregationService> _logger;

    private OpenApiDocument? _cachedDocument;
    private DateTime _lastRefresh = DateTime.MinValue;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    public OpenApiAggregationService(
        IServiceScopeFactory scopeFactory,
        IOpenApiDocumentFetcher documentFetcher,
        IOpenApiDocumentMerger documentMerger,
        ILogger<OpenApiAggregationService> logger)
    {
        _scopeFactory = scopeFactory;
        _documentFetcher = documentFetcher;
        _documentMerger = documentMerger;
        _logger = logger;
    }

    public async Task<OpenApiDocument> GetAggregatedDocumentAsync(CancellationToken cancellationToken = default)
    {
        // If cache is empty or stale (older than 5 minutes), refresh
        if (_cachedDocument == null || DateTime.UtcNow - _lastRefresh > TimeSpan.FromMinutes(5))
        {
            await RefreshAsync(cancellationToken);
        }

        return _cachedDocument ?? CreateEmptyDocument();
    }

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
            _logger.LogInformation("Starting OpenAPI document aggregation refresh");

            await using var scope = _scopeFactory.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Load all active clusters that expose swagger
            var clusters = await dbContext.Clusters
                .AsNoTracking()
                .Where(c => c.IsActive && !c.IsDeleted && c.ExposeSwagger)
                .ToListAsync(cancellationToken);

            _logger.LogInformation("Found {ClusterCount} clusters to aggregate", clusters.Count);

            var documentsToMerge = new List<OpenApiDocumentWithMetadata>();

            // Fetch OpenAPI documents from each cluster
            foreach (var cluster in clusters)
            {
                var document = await _documentFetcher.FetchDocumentAsync(
                    cluster.DestinationAddress,
                    cluster.SwaggerPrefixPath,
                    cluster.SwaggerMetadataPath,
                    cancellationToken);

                if (document != null)
                {
                    documentsToMerge.Add(new OpenApiDocumentWithMetadata(
                        document,
                        cluster.Name,
                        cluster.SwaggerPrefixPath));
                }
            }

            _logger.LogInformation("Successfully fetched {DocumentCount} OpenAPI documents", documentsToMerge.Count);

            // Merge all documents
            _cachedDocument = _documentMerger.MergeDocuments(documentsToMerge);
            _lastRefresh = DateTime.UtcNow;

            _logger.LogInformation("OpenAPI aggregation refresh completed. Document contains {PathCount} paths",
                _cachedDocument.Paths?.Count ?? 0);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OpenAPI aggregation refresh: {Message}", ex.Message);

            // Keep the old cached document if refresh fails
            if (_cachedDocument == null)
            {
                _cachedDocument = CreateEmptyDocument();
            }
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private OpenApiDocument CreateEmptyDocument()
    {
        return new OpenApiDocument
        {
            Info = new OpenApiInfo
            {
                Title = "AliArshadPro.ApplicationManager API Gateway",
                Version = "v1",
                Description = "No backend services available"
            },
            Paths = new OpenApiPaths()
        };
    }
}
