using Mvp.Domain.Abstractions;

namespace Mvp.Domain.Entities;

public class Item : IEntity<Guid>
{
    private Item(Guid id, string name, string? description)
    {
        Id = id;
        Name = name;
        Description = description;
    }

    private Item()
    {
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public static Item Create(string name, string? description) =>
        new(Guid.NewGuid(), name, description);

    public void Update(string name, string? description)
    {
        Name = name;
        Description = description;
    }
}
