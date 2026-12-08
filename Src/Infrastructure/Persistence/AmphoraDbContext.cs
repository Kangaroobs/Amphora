using Application.Abstractions.Identity;
using Application.Abstractions.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class AmphoraDbContext(DbContextOptions<AmphoraDbContext> options, ICurrentUserAccessor currentUserAccessor)
    : DbContext(options), IAmphoraDbContext
{
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id).ValueGeneratedNever();
            entity.Property(i => i.UserId).IsRequired();
            entity.Property(i => i.Name).IsRequired().HasMaxLength(Item.NameMaxLength);
            entity.Property(i => i.Description).IsRequired().HasMaxLength(Item.DescriptionMaxLength).HasDefaultValue(string.Empty);
            entity.Property(i => i.CreatedAt).IsRequired();

            // Every user-owned entity gets a filter like this so queries are scoped to the signed-in user.
            entity.HasQueryFilter(i => i.UserId == currentUserAccessor.UserId);
        });
    }
}
