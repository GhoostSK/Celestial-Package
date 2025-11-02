using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Celestial.Dal.Ef.SqlServer.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddConfiguredMsSqlDbContext<TContext>(
        this IServiceCollection services,
        string connectionString,
        IHostEnvironment environment)
        where TContext : DbContext
    {
        services.AddDbContext<TContext>(options =>
        {
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(3);
                sql.MigrationsAssembly(typeof(TContext).Assembly.FullName);
            });

#if DEBUG
            if (environment.IsDevelopment())
                options.EnableSensitiveDataLogging();
#endif
        });

        return services;
    }
}