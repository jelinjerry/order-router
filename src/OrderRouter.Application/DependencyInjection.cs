using Microsoft.Extensions.DependencyInjection;
using OrderRouter.Application.Filters;
using OrderRouter.Application.Strategies;
using OrderRouter.Application.UseCases;
using OrderRouter.Application.Validation;
using OrderRouter.Domain.Interfaces;

namespace OrderRouter.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Filter chain (registration order = execution order)
        services.AddTransient<ISupplierEligibilityFilter, ProductCategoryFilter>();
        services.AddTransient<ISupplierEligibilityFilter, GeographicFilter>();
        services.AddTransient<EligibilityFilterChain>();

        // Routing strategy (default: fewest shipments)
        services.AddTransient<IRoutingStrategy, FewestShipmentsStrategy>();

        // Application use case & validator
        services.AddTransient<OrderValidator>();
        services.AddTransient<RouteOrderUseCase>();

        return services;
    }
}
