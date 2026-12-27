using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.Serialization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AliArshadPro.ApplicationManager.Api.Transformers;

/// <summary>
/// Removes properties marked with [IgnoreDataMember] attribute from OpenAPI schema definitions.
/// This ensures that excluded properties don't appear in the API documentation.
/// Uses caching to improve performance by avoiding repeated reflection calls.
/// </summary>
public class IgnoreDataMemberSchemaTransformer : IOpenApiSchemaTransformer
{
    private static readonly ConcurrentDictionary<Type, string[]> IgnoredPropertiesCache = new();

    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        if (schema?.Properties == null || schema.Properties.Count == 0)
        {
            return Task.CompletedTask;
        }

        // Use cached reflection results to avoid repeated GetProperties() calls
        var ignoredPropertyNames = IgnoredPropertiesCache.GetOrAdd(
            context.JsonTypeInfo.Type,
            type => type.GetProperties()
                .Where(p => p.GetCustomAttribute<IgnoreDataMemberAttribute>() != null)
                .Select(p => p.Name)
                .ToArray()
        );

        if (ignoredPropertyNames.Length == 0)
        {
            return Task.CompletedTask;
        }

        foreach (var propertyName in ignoredPropertyNames)
        {
            var propertyToHide = schema.Properties.Keys
                .SingleOrDefault(x => x.Equals(propertyName, StringComparison.OrdinalIgnoreCase));

            if (propertyToHide != null)
            {
                schema.Properties.Remove(propertyToHide);
            }
        }

        return Task.CompletedTask;
    }
}
