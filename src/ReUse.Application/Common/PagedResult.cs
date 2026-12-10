namespace ReUse.Application.Common;

/// <summary>Une page d'éléments et le nombre total d'éléments correspondant à la recherche.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalItems);
