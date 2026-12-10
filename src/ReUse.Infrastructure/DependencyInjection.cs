using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReUse.Application.Items;
using ReUse.Infrastructure.Items;

namespace ReUse.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Enregistre les services de la couche Infrastructure (persistance, sécurité).</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IItemRepository, InMemoryItemRepository>();

        return services;
    }
}
