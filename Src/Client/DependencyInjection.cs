using Contracts.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Client;

public static class DependencyInjection
{
    public static IServiceCollection AddHttpDispatcher(this IServiceCollection services, Uri apiBaseAddress)
    {
        services.AddHttpClient<IDispatcher, HttpDispatcher>(client => client.BaseAddress = apiBaseAddress);

        return services;
    }
}
