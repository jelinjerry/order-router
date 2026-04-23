using OrderRouter.Application.DTOs;
using OrderRouter.Application.Filters;
using OrderRouter.Application.Validation;
using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;

namespace OrderRouter.Application.UseCases;

public sealed class RouteOrderUseCase
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly IProductRepository _productRepository;
    private readonly EligibilityFilterChain _filterChain;
    private readonly IRoutingStrategy _routingStrategy;
    private readonly OrderValidator _validator;

    public RouteOrderUseCase(
        ISupplierRepository supplierRepository,
        IProductRepository productRepository,
        EligibilityFilterChain filterChain,
        IRoutingStrategy routingStrategy,
        OrderValidator validator)
    {
        _supplierRepository = supplierRepository;
        _productRepository = productRepository;
        _filterChain = filterChain;
        _routingStrategy = routingStrategy;
        _validator = validator;
    }

    public async Task<RouteOrderResponse> ExecuteAsync(RouteOrderRequest request)
    {
        // ── Step 1: Validate ────────────────────────────────────────────────
        var validationErrors = _validator.Validate(request);
        if (validationErrors.Count > 0)
            return new RouteOrderResponse(Feasible: false, Errors: validationErrors);

        // ── Step 2: Load suppliers ──────────────────────────────────────────
        var allSuppliers = await _supplierRepository.GetAllAsync();

        // ── Step 3: Per-item eligibility ────────────────────────────────────
        var perItemEligible = new List<(OrderItem Item, Product Product, IReadOnlyList<Supplier> Eligible)>();
        var errors = new List<string>();

        foreach (var itemDto in request.Items)
        {
            // a. Resolve product
            var product = await _productRepository.FindByCodeAsync(itemDto.ProductCode);
            if (product is null)
            {
                errors.Add($"Product '{itemDto.ProductCode}' was not found.");
                continue;
            }

            // b. Build eligibility context (uses Domain EligibilityContext with ProductCategory)
            var ctx = new EligibilityContext(request.CustomerZip, request.MailOrder, product.Category);

            // c. Run filter chain
            var eligible = _filterChain.Apply(allSuppliers, ctx);

            // d. Flag infeasible if no eligible supplier
            if (eligible.Count == 0)
            {
                errors.Add($"No eligible supplier found for product '{itemDto.ProductCode}'.");
                continue;
            }

            var domainItem = new OrderItem { ProductCode = itemDto.ProductCode, Quantity = itemDto.Quantity };
            perItemEligible.Add((domainItem, product, eligible));
        }

        // ── Step 4: Return infeasible if any item couldn't be resolved ──────
        if (errors.Count > 0)
            return new RouteOrderResponse(Feasible: false, Errors: errors);

        // ── Step 5: Run routing strategy ────────────────────────────────────
        var plan = _routingStrategy.Build(perItemEligible);

        // ── Step 6: Map Domain RoutingPlan → Application DTOs ───────────────
        var routing = plan.Assignments
            .Select(a => new DTOs.SupplierAssignment(
                a.SupplierId,
                a.SupplierName,
                a.Items.Select(i => new DTOs.AssignedItem(
                    i.ProductCode,
                    i.Quantity,
                    i.Category,
                    i.FulfillmentMode)).ToList()))
            .ToList();

        return new RouteOrderResponse(Feasible: true, Routing: routing);
    }
}
