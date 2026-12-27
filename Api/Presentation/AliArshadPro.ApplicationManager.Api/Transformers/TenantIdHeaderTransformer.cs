using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AliArshadPro.ApplicationManager.Api.Transformers;

/// <summary>
/// Adds a required TenantId header parameter to all API operations for multi-tenant support.
/// </summary>
public class TenantIdHeaderTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        operation.Parameters ??= new List<IOpenApiParameter>();

        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "TenantId",
            In = ParameterLocation.Header,
            Required = true,
            Schema = new OpenApiSchema
            {
                Type = JsonSchemaType.String
            },
            Description = "The tenant identifier for multi-tenant isolation"
        });

        return Task.CompletedTask;
    }
}
