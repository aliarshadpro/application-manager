using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AliArshadPro.ApplicationManager.Api.Transformers;

/// <summary>
/// Adds Bearer JWT authentication security scheme to the OpenAPI document.
/// </summary>
public class BearerSecurityTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        var securityScheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = $@"JWT Authorization header using the Bearer scheme.{Environment.NewLine}
                  Enter 'Bearer' [space] and then your token in the text input below.
                  {Environment.NewLine}
                  Example: 'Bearer 12345abcdef'",
            In = ParameterLocation.Header,
            Name = "Authorization"
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes.Add("Bearer", securityScheme);

        // Note: Global security requirement is not added here (it was commented out in original config)
        // If you want to require authentication on all endpoints, uncomment the following:
        // document.SecurityRequirements ??= new List<OpenApiSecurityRequirement>();
        // document.SecurityRequirements.Add(new OpenApiSecurityRequirement
        // {
        //     [securityScheme] = Array.Empty<string>()
        // });

        return Task.CompletedTask;
    }
}
