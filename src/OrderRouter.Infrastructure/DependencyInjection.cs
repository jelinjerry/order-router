using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderRouter.Domain.Interfaces;
using OrderRouter.Infrastructure.Configuration;
using OrderRouter.Infrastructure.Repositories;

namespace OrderRouter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DataSourceOptions>(
            configuration.GetSection("DataSource"));

        services.AddMemoryCache();

        // Repositories (singletons — CSV parsed once per process lifetime)
        services.AddSingleton<CsvSupplierRepository>();
        services.AddSingleton<ISupplierRepository, CachedSupplierRepository>();
        services.AddSingleton<IProductRepository, CsvProductRepository>();

        return services;
    }
}
