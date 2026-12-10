using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ReUse.API.Items;
using ReUse.Application.Items;
using ReUse.Domain.Items;

namespace ReUse.API.Controllers;

/// <summary>
/// Opérations <c>listItems</c> et <c>getItem</c> du contrat openapi.yaml.
/// Les paramètres invalides sont refusés en amont (422, voir Program.cs).
/// </summary>
[ApiController]
[Route("items")]
public sealed class ItemsController(IItemRepository items) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PageResponse<ItemSummaryResponse>>> List(
        [FromQuery] ItemListQuery query, CancellationToken cancellationToken)
    {
        var criteria = new ItemSearchCriteria(
            Text: query.Text,
            Mode: query.Mode is null ? null : Enum.Parse<ItemMode>(query.Mode, ignoreCase: true),
            Category: query.Category,
            Available: query.Available,
            OwnerId: query.OwnerId);

        var result = await items.SearchAsync(criteria, query.Page, query.PageSize, cancellationToken);

        return new PageResponse<ItemSummaryResponse>(
            result.Items.Select(ItemSummaryResponse.From).ToList(), result.Page, result.PageSize, result.TotalItems);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ItemResponse>> Get(
        [FromRoute, Range(1, long.MaxValue, ErrorMessage = "Doit être un entier supérieur ou égal à 1.")] long id,
        CancellationToken cancellationToken)
    {
        var item = await items.FindAsync(id, cancellationToken);
        if (item is null)
        {
            return Problem(
                type: "/problems/not-found",
                title: "Ressource introuvable",
                statusCode: StatusCodes.Status404NotFound,
                detail: $"L'objet {id} n'existe pas.",
                instance: Request.Path);
        }

        return ItemResponse.From(item);
    }
}
