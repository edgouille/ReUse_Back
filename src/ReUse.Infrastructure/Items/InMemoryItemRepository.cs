using ReUse.Application.Common;
using ReUse.Application.Items;
using ReUse.Domain.Items;

namespace ReUse.Infrastructure.Items;

/// <summary>
/// Dépôt en mémoire, provisoire en attendant la base de données.
/// Il contient un jeu de données de démonstration.
/// </summary>
public sealed class InMemoryItemRepository : IItemRepository
{
    private readonly List<Item> _items = DemoItems();

    public Task<Item?> FindAsync(long id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(item => item.Id == id));

    public Task<PagedResult<Item>> SearchAsync(
        ItemSearchCriteria criteria, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        IEnumerable<Item> query = _items;

        if (!string.IsNullOrWhiteSpace(criteria.Text))
        {
            query = query.Where(item =>
                item.Title.Contains(criteria.Text, StringComparison.OrdinalIgnoreCase) ||
                item.Description.Contains(criteria.Text, StringComparison.OrdinalIgnoreCase));
        }
        if (criteria.Mode is { } mode) query = query.Where(item => item.Mode == mode);
        if (criteria.Category is { } category) query = query.Where(item => item.Category == category);
        if (criteria.Available is { } available) query = query.Where(item => item.Available == available);
        if (criteria.OwnerId is { } ownerId) query = query.Where(item => item.OwnerId == ownerId);

        var matches = query.OrderBy(item => item.Id).ToList();
        var pageItems = matches.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult(new PagedResult<Item>(pageItems, page, pageSize, matches.Count));
    }

    private static List<Item> DemoItems() =>
    [
        new() { Id = 301, Title = "Vélo enfant 16 pouces", Description = "Bon état, freins révisés.", Category = "sport", Mode = ItemMode.Donation, OwnerId = 12, CreatedAt = Utc(2026, 10, 5, 14, 0) },
        new() { Id = 302, Title = "Tente 2 places", Description = "Montage en 5 minutes, sardines fournies.", Category = "loisirs", Mode = ItemMode.Loan, OwnerId = 12, CreatedAt = Utc(2026, 10, 6, 9, 30) },
        new() { Id = 303, Title = "Perceuse sans fil", Description = "Deux batteries, chargeur et coffret.", Category = "bricolage", Mode = ItemMode.Loan, OwnerId = 13, CreatedAt = Utc(2026, 10, 8, 18, 15) },
        new() { Id = 310, Title = "Platine vinyle", Description = "Fonctionne, cellule à changer.", Category = "musique", Mode = ItemMode.Exchange, OwnerId = 12, CreatedAt = Utc(2026, 10, 12, 11, 0) },
        new() { Id = 320, Title = "Appareil photo argentique", Description = "Boîtier seul, révisé en 2025.", Category = "photo", Mode = ItemMode.Exchange, OwnerId = 13, CreatedAt = Utc(2026, 10, 14, 16, 45) },
        new() { Id = 330, Title = "Lot de livres jeunesse", Description = "Une vingtaine d'albums, 3 à 6 ans.", Category = "livres", Mode = ItemMode.Donation, Available = false, OwnerId = 14, CreatedAt = Utc(2026, 10, 20, 8, 0) },
    ];

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute) =>
        new(year, month, day, hour, minute, 0, TimeSpan.Zero);
}
