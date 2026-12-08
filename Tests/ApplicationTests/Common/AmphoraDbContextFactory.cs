using Application.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Application.UnitTests.Common;

internal static class AmphoraDbContextFactory
{
    public static AmphoraDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AmphoraDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString(),
                o => o.EnableNullChecks(false))
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        var context = new AmphoraDbContext(options, new SingleUserCurrentUserAccessor());

        context.Database.EnsureCreated();

        return context;
    }

    public static void Destroy(AmphoraDbContext context)
    {
        context.Database.EnsureDeleted();

        context.Dispose();
    }
}