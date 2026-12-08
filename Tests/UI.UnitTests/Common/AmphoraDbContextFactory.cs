using Application.Identity;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace UI.UnitTests.Common;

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
}