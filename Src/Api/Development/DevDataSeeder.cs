using Api.Identity;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Development;

// Development-only: gives a fresh database a known login and a few rows so the UI has something to show.
public static class DevDataSeeder
{
    public const string DevUserEmail = "dev@amphora.local";
    public const string DevUserPassword = "MadeUpMagicTurtleGuy1@";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var db = sp.GetRequiredService<AmphoraDbContext>();

        var userId = await EnsureDevUserAsync(userManager);
        await EnsureItemsAsync(db, userId);
    }

    private static async Task<Guid> EnsureDevUserAsync(UserManager<ApplicationUser> userManager)
    {
        var existing = await userManager.FindByEmailAsync(DevUserEmail);
        if (existing is not null)
            return existing.Id;

        var user = new ApplicationUser { UserName = DevUserEmail, Email = DevUserEmail };
        var result = await userManager.CreateAsync(user, DevUserPassword);

        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Failed to create dev seed user: {string.Join("; ", result.Errors.Select(e => e.Description))}");

        return user.Id;
    }

    private static async Task EnsureItemsAsync(AmphoraDbContext db, Guid userId)
    {
        var alreadySeeded = await db.Items
            .IgnoreQueryFilters()
            .AnyAsync(i => i.UserId == userId);

        if (alreadySeeded)
            return;

        var now = DateTime.UtcNow;
        var items = new[]
        {
            new Item(userId, "First sample item", "Seeded by DevDataSeeder.", now.AddDays(-3)),
            new Item(userId, "Second sample item", "", now.AddDays(-1)),
            new Item(userId, "Third sample item", "Edit or delete me.", now)
        };

        await db.Items.AddRangeAsync(items);
        await db.SaveChangesAsync();
    }
}
