using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Application.UnitTests.Persistence;

public class AmphoraDbContextTests
{
    private static AmphoraDbContext CreateContext(string databaseName, Guid userId)
    {
        var options = new DbContextOptionsBuilder<AmphoraDbContext>()
            .UseInMemoryDatabase(databaseName, o => o.EnableNullChecks(false))
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        var context = new AmphoraDbContext(options, new StubCurrentUserAccessor(userId));
        context.Database.EnsureCreated();

        return context;
    }

    // The pattern every user-owned entity should follow: rows carry a UserId and the query filter hides other users' rows.
    [Fact]
    public async Task Items_Are_Scoped_To_The_Current_User()
    {
        var databaseName = Guid.NewGuid().ToString();
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();

        await using (var contextA = CreateContext(databaseName, userA))
        {
            await contextA.Items.AddAsync(new Item(userA, "Item A", "", DateTime.Now));
            await contextA.SaveChangesAsync();
        }

        await using (var contextB = CreateContext(databaseName, userB))
        {
            await contextB.Items.AddAsync(new Item(userB, "Item B", "", DateTime.Now));
            await contextB.SaveChangesAsync();

            var visibleToB = await contextB.Items.ToListAsync();
            visibleToB.Should().ContainSingle(i => i.Name == "Item B");
        }

        await using (var contextA = CreateContext(databaseName, userA))
        {
            var visibleToA = await contextA.Items.ToListAsync();
            visibleToA.Should().ContainSingle(i => i.Name == "Item A");
        }
    }
}
