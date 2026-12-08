using Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDispatcher, Dispatcher>();

        var assembly = Assembly.GetExecutingAssembly();

        var handlers = assembly
            .GetTypes()
            .Where(type => !type.IsAbstract && !type.IsInterface)
            .SelectMany(type => type.GetInterfaces(), (type, @interface) => new { type, @interface })
            .Where(ti =>
                ti.@interface.IsGenericType &&
                ti.@interface.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

        foreach (var handler in handlers)
        {
            services.AddScoped(handler.@interface, handler.type);
        }

        return services;
    }
}