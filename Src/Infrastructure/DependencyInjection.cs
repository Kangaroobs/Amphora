using Application.Abstractions.Persistence;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString = null)
    {
        connectionString ??= "Data Source=" + Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "amphora.db");

        services.AddDbContext<AmphoraDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IAmphoraDbContext>(sp => sp.GetRequiredService<AmphoraDbContext>());

        return services;
    }
}
