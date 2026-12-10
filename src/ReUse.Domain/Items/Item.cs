namespace ReUse.Domain.Items;

/// <summary>Un objet proposé par un membre.</summary>
public sealed class Item
{
    public required long Id { get; init; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public required ItemMode Mode { get; set; }

    /// <summary><c>false</c> quand l'objet est retiré ou engagé.</summary>
    public bool Available { get; set; } = true;

    public required long OwnerId { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
}
