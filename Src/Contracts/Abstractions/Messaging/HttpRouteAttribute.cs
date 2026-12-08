namespace Contracts.Abstractions.Messaging;

[AttributeUsage(AttributeTargets.Class)]
public sealed class HttpRouteAttribute(string method, string template) : Attribute
{
    public string Method { get; } = method;
    public string Template { get; } = template;
}
