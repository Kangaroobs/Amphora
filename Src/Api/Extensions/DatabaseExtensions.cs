using Api.Identity;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Extensions;

public static class DatabaseExtensions
{
    /// <summary>Applies pending migrations for both the app and identity DbContexts.</summary>
    public static WebApplication MigrateDatabases(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        scope.ServiceProvider.GetRequiredService<AmphoraDbContext>().Database.Migrate();
        scope.ServiceProvider.GetRequiredService<AmphoraIdentityDbContext>().Database.Migrate();

        return app;
    }
}
