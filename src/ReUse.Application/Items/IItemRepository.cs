using ReUse.Application.Common;
using ReUse.Domain.Items;

namespace ReUse.Application.Items;

/// <summary>Accès en lecture aux objets. Implémenté dans la couche Infrastructure.</summary>
public interface IItemRepository
{
    Task<Item?> FindAsync(long id, CancellationToken cancellationToken = default);

    Task<PagedResult<Item>> SearchAsync(
        ItemSearchCriteria criteria, int page, int pageSize, CancellationToken cancellationToken = default);
}
