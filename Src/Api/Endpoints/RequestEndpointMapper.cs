using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.ComponentModel;
using Contracts.Abstractions.Messaging;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;

namespace Api.Endpoints;

/// <summary>
/// Maps every request type in Contracts that declares an [HttpRoute] to an authorized minimal-API endpoint that
/// binds the request and hands it to IDispatcher. Binding follows the same rules as the client's HttpDispatcher
/// (see <see cref="RequestRoute"/>): {token} properties come from the path, the rest from the JSON body.
/// A new feature therefore needs no hand-written endpoint. Hand-write one only for something that is not a
/// dispatcher request (like the anonymous auth endpoints).
/// </summary>
public static class RequestEndpointMapper
{
    private static readonly MethodInfo MapRouteMethod =
        typeof(RequestEndpointMapper).GetMethod(nameof(MapRoute), BindingFlags.NonPublic | BindingFlags.Static)!;

    public static IEndpointRouteBuilder MapRequestEndpoints(this IEndpointRouteBuilder app)
    {
        foreach (var route in RequestRoute.Discover(typeof(IDispatcher).Assembly))
            MapRouteMethod.MakeGenericMethod(route.ResponseType).Invoke(null, [app, route]);

        return app;
    }

    private static void MapRoute<TResponse>(IEndpointRouteBuilder app, RequestRoute route)
    {
        app.MapMethods(route.Template, [route.Method], async (HttpContext http, IDispatcher dispatcher, IOptions<JsonOptions> json, CancellationToken cancellationToken) =>
        {
            var (request, error) = await BindAsync(http, route, json.Value.SerializerOptions, cancellationToken);
            if (request is null)
                return Results.BadRequest(new { message = error });

            var result = await dispatcher.Send((IRequest<TResponse>)request, cancellationToken);

            // bool means "did it exist / succeed": false is a 404, mirroring HttpDispatcher's 404 => false.
            return result is bool succeeded
                ? (succeeded ? Results.Ok() : Results.NotFound())
                : Results.Ok(result);
        })
        .RequireAuthorization()
        .WithName(route.RequestType.Name)
        .WithTags(TagFor(route.RequestType))
        .WithMetadata(route);
    }

    // "Contracts.Features.Items.AddItem" => "Items"
    private static string TagFor(Type requestType)
    {
        var segments = (requestType.Namespace ?? string.Empty).Split('.');
        var featuresIndex = Array.IndexOf(segments, "Features");
        return featuresIndex >= 0 && featuresIndex + 1 < segments.Length ? segments[featuresIndex + 1] : "Api";
    }

    private static async Task<(object? Request, string? Error)> BindAsync(
        HttpContext http, RequestRoute route, JsonSerializerOptions jsonOptions, CancellationToken cancellationToken)
    {
        var constructor = route.RequestType.GetConstructors().OrderByDescending(c => c.GetParameters().Length).First();
        var parameters = constructor.GetParameters();
        var arguments = new object?[parameters.Length];

        var bodyProperties = route.BodyProperties;
        JsonObject? bodyObject = null;

        if (bodyProperties.Count > 0)
        {
            if (!http.Request.HasJsonContentType())
                return (null, "A JSON request body is required.");

            if (bodyProperties.Count > 1)
            {
                bodyObject = await http.Request.ReadFromJsonAsync<JsonObject>(jsonOptions, cancellationToken);
                if (bodyObject is null)
                    return (null, "A JSON request body is required.");
            }
        }

        for (var i = 0; i < parameters.Length; i++)
        {
            var parameter = parameters[i];
            var routeProperty = route.RouteProperties.FirstOrDefault(p => string.Equals(p.Name, parameter.Name, StringComparison.OrdinalIgnoreCase));
            var bodyProperty = bodyProperties.FirstOrDefault(p => string.Equals(p.Name, parameter.Name, StringComparison.OrdinalIgnoreCase));

            if (routeProperty is not null)
            {
                var raw = Convert.ToString(http.Request.RouteValues[routeProperty.Name], System.Globalization.CultureInfo.InvariantCulture);

                try
                {
                    arguments[i] = TypeDescriptor.GetConverter(parameter.ParameterType).ConvertFromInvariantString(raw!);
                }
                catch (Exception ex) when (ex is NotSupportedException or FormatException)
                {
                    return (null, $"Route value '{routeProperty.Name}' is not valid.");
                }
            }
            else if (bodyProperty is not null && bodyObject is null)
            {
                // Single body property: the whole body is that property's value.
                arguments[i] = await http.Request.ReadFromJsonAsync(parameter.ParameterType, jsonOptions, cancellationToken);
                if (arguments[i] is null)
                    return (null, "A JSON request body is required.");
            }
            else if (bodyProperty is not null && bodyObject is not null)
            {
                // Several body properties: a JSON object keyed by property name (case-insensitive).
                var node = bodyObject.FirstOrDefault(kv => string.Equals(kv.Key, bodyProperty.Name, StringComparison.OrdinalIgnoreCase)).Value;
                arguments[i] = node?.Deserialize(parameter.ParameterType, jsonOptions);
            }
            else
            {
                arguments[i] = parameter.HasDefaultValue ? parameter.DefaultValue : null;
            }
        }

        return (constructor.Invoke(arguments), null);
    }
}
