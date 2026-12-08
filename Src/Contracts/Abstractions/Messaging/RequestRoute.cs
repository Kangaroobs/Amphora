using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Contracts.Abstractions.Messaging;

/// <summary>
/// Describes how a request type maps onto HTTP, derived from its <see cref="HttpRouteAttribute"/>.
/// The client's HttpDispatcher and the Api's endpoint mapper both build on this so the two sides cannot drift:
/// properties named by a <c>{token}</c> in the template travel in the path; the rest travel in the body
/// (a single remaining property is the raw body, several become a JSON object keyed by property name).
/// </summary>
public sealed partial class RequestRoute
{
    private static readonly ConcurrentDictionary<Type, RequestRoute> Cache = new();

    private RequestRoute(Type requestType, Type responseType, HttpRouteAttribute route, PropertyInfo[] routeProperties, PropertyInfo[] bodyProperties)
    {
        RequestType = requestType;
        ResponseType = responseType;
        Method = route.Method;
        Template = route.Template;
        RouteProperties = routeProperties;
        BodyProperties = bodyProperties;
    }

    public Type RequestType { get; }
    public Type ResponseType { get; }
    public string Method { get; }
    public string Template { get; }
    public IReadOnlyList<PropertyInfo> RouteProperties { get; }
    public IReadOnlyList<PropertyInfo> BodyProperties { get; }

    /// <summary>Returns the route for a request type; throws <see cref="NotSupportedException"/> when it has no [HttpRoute].</summary>
    public static RequestRoute For(Type requestType) => Cache.GetOrAdd(requestType, Create);

    /// <summary>Every concrete request type in the assembly that declares an [HttpRoute].</summary>
    public static IEnumerable<RequestRoute> Discover(Assembly assembly) =>
        assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false } && type.GetCustomAttribute<HttpRouteAttribute>() is not null)
            .Where(type => GetResponseType(type) is not null)
            .Select(For);

    /// <summary>The request's path with each <c>{token}</c> replaced by the matching property value.</summary>
    public string BuildPath(object request) =>
        RouteTokenPattern().Replace(Template, match =>
        {
            var property = RouteProperties.First(p => string.Equals(p.Name, match.Groups[1].Value, StringComparison.OrdinalIgnoreCase));
            return Uri.EscapeDataString(property.GetValue(request)?.ToString() ?? string.Empty);
        });

    /// <summary>The JSON body for the request, or null when every property travels in the path.</summary>
    public object? BuildBody(object request)
    {
        if (BodyProperties.Count == 0)
            return null;

        if (BodyProperties.Count == 1)
            return BodyProperties[0].GetValue(request);

        var body = new JsonObject();
        foreach (var property in BodyProperties)
            body[property.Name] = JsonSerializer.SerializeToNode(property.GetValue(request), property.PropertyType);

        return body;
    }

    private static RequestRoute Create(Type requestType)
    {
        var route = requestType.GetCustomAttribute<HttpRouteAttribute>()
            ?? throw new NotSupportedException($"No [HttpRoute] registered for request type '{requestType.Name}'.");

        var responseType = GetResponseType(requestType)
            ?? throw new NotSupportedException($"'{requestType.Name}' does not implement IRequest<TResponse>.");

        var properties = requestType.GetProperties();
        var consumed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var routeProperties = new List<PropertyInfo>();

        foreach (Match match in RouteTokenPattern().Matches(route.Template))
        {
            var property = properties.FirstOrDefault(p => string.Equals(p.Name, match.Groups[1].Value, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException($"Route token '{{{match.Groups[1].Value}}}' has no matching property on '{requestType.Name}'.");

            consumed.Add(property.Name);
            routeProperties.Add(property);
        }

        var bodyProperties = properties.Where(p => !consumed.Contains(p.Name)).ToArray();

        return new RequestRoute(requestType, responseType, route, routeProperties.ToArray(), bodyProperties);
    }

    private static Type? GetResponseType(Type requestType) =>
        requestType.GetInterfaces()
            .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>))
            ?.GetGenericArguments()[0];

    [GeneratedRegex(@"\{(\w+)\}")]
    private static partial Regex RouteTokenPattern();
}
