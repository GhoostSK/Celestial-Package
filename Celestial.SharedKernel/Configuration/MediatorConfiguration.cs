using Microsoft.Extensions.DependencyInjection;

namespace Celestial.SharedKernel.Configuration;

public static class MediatorConfiguration
{
    public static IServiceCollection AddMediatorHandlers(this IServiceCollection services)
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic && a.FullName != null)
            .ToArray();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assemblies));
        return services;
    }
}