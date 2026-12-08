using Microsoft.Extensions.DependencyInjection;
using UI.Features.Items;
using UI.Features.Settings;
using UI.State;

namespace UI;

public static class DependencyInjection
{
    public static IServiceCollection AddUI(this IServiceCollection services)
    {
        services.AddScoped<ItemsState>();
        services.AddScoped<SettingsState>();
        services.AddScoped<NavigationUiState>();
        services.AddScoped<AppState>();
        return services;
    }
}
