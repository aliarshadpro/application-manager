namespace AliArshadPro.ApplicationManager.ApiGateway.Services;

public class OpenApiDocumentMerger : IOpenApiDocumentMerger
{
    private readonly ILogger<OpenApiDocumentMerger> _logger;

    public OpenApiDocumentMerger(ILogger<OpenApiDocumentMerger> logger)
    {
        _logger = logger;
    }

    public OpenApiDocument MergeDocuments(IEnumerable<OpenApiDocumentWithMetadata> documents)
    {
        var mergedDocument = new OpenApiDocument
        {
            Info = new OpenApiInfo
            {
                Title = "AliArshadPro.ApplicationManager API Gateway - Aggregated APIs",
                Version = "v1",
                Description = "Aggregated OpenAPI documentation for all services behind the API Gateway"
            },
            Servers = new List<OpenApiServer>(),
            Paths = new OpenApiPaths(),
            Components = new OpenApiComponents
            {
                Schemas = new Dictionary<string, IOpenApiSchema>(),
                SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>()
            },
            Tags = new HashSet<OpenApiTag>()
        };

        foreach (var docWithMetadata in documents)
        {
            try
            {
                _logger.LogInformation("Merging document from service {ServiceName} with prefix {PrefixPath}",
                    docWithMetadata.ServiceName, docWithMetadata.PrefixPath ?? "(none)");

                MergePaths(mergedDocument, docWithMetadata);
                MergeSchemas(mergedDocument, docWithMetadata.Document);
                MergeSecuritySchemes(mergedDocument, docWithMetadata.Document);
                MergeTags(mergedDocument, docWithMetadata.Document, docWithMetadata.ServiceName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error merging document from service {ServiceName}: {Message}",
                    docWithMetadata.ServiceName, ex.Message);
            }
        }

        _logger.LogInformation("Merged document contains {PathCount} paths", mergedDocument.Paths.Count);

        return mergedDocument;
    }

    private void MergePaths(OpenApiDocument target, OpenApiDocumentWithMetadata source)
    {
        if (source.Document.Paths == null || source.Document.Paths.Count == 0)
        {
            return;
        }

        foreach (var (path, pathItem) in source.Document.Paths)
        {
            // Apply prefix if specified (this is the external path that clients see)
            var prefixedPath = !string.IsNullOrWhiteSpace(source.PrefixPath)
                ? $"{source.PrefixPath.TrimEnd('/')}{path}"
                : path;

            // Keep original tags from backend service (don't add service-level tags to avoid duplication)
            // The operations will be grouped by their controller/feature tags from the backend

            // Handle path conflicts by appending service name
            if (target.Paths.ContainsKey(prefixedPath))
            {
                _logger.LogWarning("Path conflict detected: {Path}. Appending service name.", prefixedPath);
                prefixedPath = $"{prefixedPath}-{source.ServiceName}";
            }

            target.Paths.Add(prefixedPath, pathItem);
        }
    }

    private void MergeSchemas(OpenApiDocument target, OpenApiDocument source)
    {
        if (source.Components?.Schemas == null || source.Components.Schemas.Count == 0)
        {
            return;
        }

        target.Components ??= new OpenApiComponents();
        target.Components.Schemas ??= new Dictionary<string, IOpenApiSchema>();

        foreach (var (schemaName, schema) in source.Components.Schemas)
        {
            var finalSchemaName = schemaName;
            var counter = 1;

            // Handle schema name conflicts
            while (target.Components.Schemas.ContainsKey(finalSchemaName))
            {
                finalSchemaName = $"{schemaName}{counter}";
                counter++;
            }

            if (finalSchemaName != schemaName)
            {
                _logger.LogDebug("Schema name conflict: {OriginalName} renamed to {NewName}",
                    schemaName, finalSchemaName);
            }

            target.Components.Schemas.Add(finalSchemaName, schema);
        }
    }

    private void MergeSecuritySchemes(OpenApiDocument target, OpenApiDocument source)
    {
        if (source.Components?.SecuritySchemes == null || source.Components.SecuritySchemes.Count == 0)
        {
            return;
        }

        target.Components ??= new OpenApiComponents();
        target.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        foreach (var (schemeName, scheme) in source.Components.SecuritySchemes)
        {
            if (!target.Components.SecuritySchemes.ContainsKey(schemeName))
            {
                target.Components.SecuritySchemes.Add(schemeName, scheme);
            }
        }
    }

    private void MergeTags(OpenApiDocument target, OpenApiDocument source, string serviceName)
    {
        target.Tags ??= new HashSet<OpenApiTag>();

        // Add a tag for the service
        if (!target.Tags.Any(t => t.Name == serviceName))
        {
            target.Tags.Add(new OpenApiTag
            {
                Name = serviceName,
                Description = $"Endpoints from {serviceName} service"
            });
        }

        // Merge tags from source document
        if (source.Tags != null)
        {
            foreach (var tag in source.Tags)
            {
                if (!target.Tags.Any(t => t.Name == tag.Name))
                {
                    target.Tags.Add(tag);
                }
            }
        }
    }
}
