using Microsoft.Extensions.DependencyInjection;

namespace ReUse.Application;

public static class DependencyInjection
{
    /// <summary>Enregistre les services de la couche Application (cas d'usage, validateurs).</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
