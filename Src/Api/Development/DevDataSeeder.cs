using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Api.Development;

// Development-only: gives a fresh database a few rows so the UI has something to show.
public static class DevDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AmphoraDbContext>();

        if (await db.Items.AnyAsync())
            return;

        var now = DateTime.UtcNow;
        var items = new[]
        {
            new Item("First sample item", "Seeded by DevDataSeeder.", now.AddDays(-3)),
            new Item("Second sample item", "", now.AddDays(-1)),
            new Item("Third sample item", "Edit or delete me.", now)
        };

        await db.Items.AddRangeAsync(items);
        await db.SaveChangesAsync();
    }
}
