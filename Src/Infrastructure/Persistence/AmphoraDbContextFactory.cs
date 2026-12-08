using Application.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Persistence;

public sealed class AmphoraDbContextFactory : IDesignTimeDbContextFactory<AmphoraDbContext>
{
    public AmphoraDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AmphoraDbContext>()
            .UseSqlite("Data Source=amphora.db")
            .Options;

        return new AmphoraDbContext(options, new SingleUserCurrentUserAccessor());
    }
}
