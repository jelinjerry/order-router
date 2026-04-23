using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;

namespace OrderRouter.Application.Filters;

/// <summary>
/// Chain of Responsibility link 1 — keeps only suppliers that handle
/// the product category required by the current order item.
/// </summary>
public sealed class ProductCategoryFilter : ISupplierEligibilityFilter
{
    public IEnumerable<Supplier> Filter(IEnumerable<Supplier> suppliers, EligibilityContext ctx)
        => suppliers.Where(s => s.HandlesCategory(ctx.ProductCategory));
}
