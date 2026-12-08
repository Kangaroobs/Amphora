namespace Application.UnitTests.Common;

public static class ItemFaker
{
    private static readonly Faker _faker = new();

    public static Item Generate(int daysOld = 0) =>
        Item.Reconstitute(
            Guid.NewGuid(),
            _faker.Commerce.ProductName(),
            _faker.Commerce.ProductDescription(),
            DateTime.Now.AddDays(-daysOld));

    public static List<Item> GenerateMany(int count, int daysOld = 0) =>
        Enumerable.Range(0, count).Select(_ => Generate(daysOld)).ToList();
}
