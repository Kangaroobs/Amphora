using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Extensions;

public static class DatabaseExtensions
{
    /// <summary>Applies pending migrations for the app DbContext.</summary>
    public static WebApplication MigrateDatabases(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        scope.ServiceProvider.GetRequiredService<AmphoraDbContext>().Database.Migrate();

        return app;
    }
}
