using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AliArshadPro.ApplicationManager.Api.Transformers;

/// <summary>
/// Maps GUID types to string schema without format specification.
/// This ensures consistent representation across different client generators.
/// </summary>
public class GuidSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        var type = context.JsonTypeInfo.Type;

        // Handle both Guid and Nullable<Guid>
        if (type == typeof(Guid) || type == typeof(Guid?))
        {
            schema.Type = JsonSchemaType.String;
            schema.Format = null; // Remove format to match original Swashbuckle configuration
        }

        return Task.CompletedTask;
    }
}
