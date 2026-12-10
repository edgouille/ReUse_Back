using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace ReUse.API.Items;

/// <summary>
/// Paramètres de <c>GET /items</c>. Les limites recopient celles du contrat
/// (components/parameters et paramètres de listItems).
/// </summary>
public sealed class ItemListQuery
{
    [FromQuery(Name = "q")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Entre 2 et 100 caractères.")]
    public string? Text { get; init; }

    [FromQuery(Name = "mode")]
    [RegularExpression("^(donation|loan|exchange)$", ErrorMessage = "Valeurs permises : donation, loan, exchange.")]
    public string? Mode { get; init; }

    [FromQuery(Name = "category")]
    [RegularExpression("^[a-z][a-z-]{1,29}$", ErrorMessage = "Identifiant de catégorie invalide.")]
    public string? Category { get; init; }

    [FromQuery(Name = "available")]
    public bool? Available { get; init; }

    [FromQuery(Name = "ownerId")]
    [Range(1, long.MaxValue, ErrorMessage = "Doit être un entier supérieur ou égal à 1.")]
    public long? OwnerId { get; init; }

    [FromQuery(Name = "page")]
    [Range(1, int.MaxValue, ErrorMessage = "Doit être un entier supérieur ou égal à 1.")]
    public int Page { get; init; } = 1;

    [FromQuery(Name = "pageSize")]
    [Range(1, 100, ErrorMessage = "Doit être compris entre 1 et 100.")]
    public int PageSize { get; init; } = 20;
}
