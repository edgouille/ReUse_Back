using ReUse.Domain.Items;

namespace ReUse.API.Items;

// Formes de réponse décrites dans openapi.yaml (components/schemas).

/// <summary>Schéma <c>ItemSummary</c> : un objet dans une liste.</summary>
public sealed record ItemSummaryResponse(long Id, string Title, string Category, ItemMode Mode, bool Available, long OwnerId)
{
    public static ItemSummaryResponse From(Item item) =>
        new(item.Id, item.Title, item.Category, item.Mode, item.Available, item.OwnerId);
}

/// <summary>Schéma <c>Item</c> : un objet en détail.</summary>
public sealed record ItemResponse(
    long Id, string Title, string Description, string Category, ItemMode Mode, bool Available, long OwnerId,
    DateTimeOffset CreatedAt)
{
    public static ItemResponse From(Item item) =>
        new(item.Id, item.Title, item.Description, item.Category, item.Mode, item.Available, item.OwnerId, item.CreatedAt);
}

/// <summary>Schémas <c>PageMeta</c> + <c>data</c> : une page d'une liste.</summary>
public sealed record PageResponse<T>(IReadOnlyList<T> Data, int Page, int PageSize, int TotalItems);
