using Application.Abstractions.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public sealed class AmphoraDbContext(DbContextOptions<AmphoraDbContext> options)
    : DbContext(options), IAmphoraDbContext
{
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Item>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id).ValueGeneratedNever();
            entity.Property(i => i.Name).IsRequired().HasMaxLength(Item.NameMaxLength);
            entity.Property(i => i.Description).IsRequired().HasMaxLength(Item.DescriptionMaxLength).HasDefaultValue(string.Empty);
            entity.Property(i => i.CreatedAt).IsRequired();
        });
    }
}
