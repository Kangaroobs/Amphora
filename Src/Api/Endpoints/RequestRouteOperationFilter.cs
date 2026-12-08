using Contracts.Abstractions.Messaging;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Endpoints;

/// <summary>
/// Auto-mapped endpoints bind from HttpContext, so ApiExplorer cannot see their parameters. This filter reads the
/// <see cref="RequestRoute"/> attached as endpoint metadata and documents the path parameters and JSON body.
/// </summary>
public sealed class RequestRouteOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var route = context.ApiDescription.ActionDescriptor.EndpointMetadata.OfType<RequestRoute>().FirstOrDefault();
        if (route is null)
            return;

        foreach (var property in route.RouteProperties)
        {
            operation.Parameters ??= [];
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = property.Name.ToLowerInvariant(),
                In = ParameterLocation.Path,
                Required = true,
                Schema = context.SchemaGenerator.GenerateSchema(property.PropertyType, context.SchemaRepository)
            });
        }

        // A single body property is the raw body; several are described by the request type itself.
        var bodyType = route.BodyProperties.Count switch
        {
            0 => null,
            1 => route.BodyProperties[0].PropertyType,
            _ => route.RequestType
        };

        if (bodyType is not null)
        {
            operation.RequestBody = new OpenApiRequestBody
            {
                Required = true,
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["application/json"] = new() { Schema = context.SchemaGenerator.GenerateSchema(bodyType, context.SchemaRepository) }
                }
            };
        }
    }
}
