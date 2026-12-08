using Client.Auth;
using Contracts.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Client;

public static class DependencyInjection
{
    public static IServiceCollection AddHttpDispatcher(this IServiceCollection services, Uri apiBaseAddress)
    {
        services.AddTransient<AuthorizationMessageHandler>();

        services.AddHttpClient<IDispatcher, HttpDispatcher>(client => client.BaseAddress = apiBaseAddress)
            .AddHttpMessageHandler<AuthorizationMessageHandler>();

        services.AddHttpClient<IAuthService, HttpAuthService>(client => client.BaseAddress = apiBaseAddress)
            .AddHttpMessageHandler<AuthorizationMessageHandler>();

        return services;
    }
}
