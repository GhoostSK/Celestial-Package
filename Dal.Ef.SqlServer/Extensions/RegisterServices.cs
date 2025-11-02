using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Celestial.Dal.Ef.SqlServer.Extensions;

public static class ServiceRegistrationExtensions
{
    public static IServiceCollection RegisterServices(this IServiceCollection services)
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();

        // Validators
        services.Scan(selector => selector
            .FromAssemblies(assemblies)
            .AddClasses(filter => filter.AssignableTo(typeof(IValidator<>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime());

        // MediatR Handlers
        services.Scan(selector => selector
            .FromAssemblies(assemblies)
            .AddClasses(filter => filter.AssignableTo(typeof(IRequestHandler<,>)))
            .AsImplementedInterfaces()
            .WithTransientLifetime());

        // Scoped / Singleton / Transient lifetimes
        services.Scan(selector => selector
            .FromAssemblies(assemblies)
            .AddClasses(filter => filter.AssignableTo<IScopeLifetime>())
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.Scan(selector => selector
            .FromAssemblies(assemblies)
            .AddClasses(filter => filter.AssignableTo<ISingletonLifetime>())
            .AsImplementedInterfaces()
            .WithSingletonLifetime());

        services.Scan(selector => selector
            .FromAssemblies(assemblies)
            .AddClasses(filter => filter.AssignableTo<ITransientLifetime>())
            .AsImplementedInterfaces()
            .WithTransientLifetime());

        return services;
    }
}

public interface IScopeLifetime
{
}

public interface ISingletonLifetime
{
}

public interface ITransientLifetime
{
}