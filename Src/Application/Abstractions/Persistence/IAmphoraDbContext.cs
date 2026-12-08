namespace Application.Abstractions.Persistence;

public interface IAmphoraDbContext
{
    DbSet<Item> Items { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
