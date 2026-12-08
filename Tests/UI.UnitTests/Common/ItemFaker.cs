using Bogus;
using Domain.Entities;

namespace UI.UnitTests.Common;

internal static class ItemFaker
{
    private static readonly Faker _faker = new();

    public static Item Generate(int daysOld = 0) =>
        Item.Reconstitute(
            Guid.NewGuid(),
            _faker.Commerce.ProductName(),
            _faker.Commerce.ProductDescription(),
            DateTime.Now.AddDays(-daysOld));
}
