namespace Domain.Entities;

// Sample entity that demonstrates the vertical-slice pattern: private EF constructor, public validating
// constructor, Reconstitute() for rehydration, explicit mutators. Delete it when starting a real project.
public sealed class Item
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 1000;

    private Item() { }

    public Item(Guid userId, string name, string description, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        UserId = userId;
        Name = name.Trim();
        Description = description.Trim();
        CreatedAt = createdAt;
    }

    public static Item Reconstitute(Guid id, string name, string description, DateTime createdAt, Guid userId = default) =>
        new() { Id = id, UserId = userId, Name = name, Description = description, CreatedAt = createdAt };

    public void Edit(string name, string description, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        Name = name.Trim();
        Description = description.Trim();
        CreatedAt = createdAt;
    }
}
