using ReUse.Domain.Items;

namespace ReUse.Application.Items;

/// <summary>Filtres de recherche d'objets ; tous facultatifs, ils se combinent.</summary>
public sealed record ItemSearchCriteria(
    string? Text = null,
    ItemMode? Mode = null,
    string? Category = null,
    bool? Available = null,
    long? OwnerId = null);
