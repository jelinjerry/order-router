using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;

namespace OrderRouter.Application.Filters;

/// <summary>
/// Composes all registered <see cref="ISupplierEligibilityFilter"/> links into
/// a single pass. Adding a new eligibility rule = registering a new class;
/// this composer never changes (Open/Closed Principle).
/// </summary>
public sealed class EligibilityFilterChain
{
    private readonly IEnumerable<ISupplierEligibilityFilter> _filters;

    public EligibilityFilterChain(IEnumerable<ISupplierEligibilityFilter> filters)
    {
        _filters = filters;
    }

    public IReadOnlyList<Supplier> Apply(IEnumerable<Supplier> all, EligibilityContext ctx)
        => _filters.Aggregate(all, (current, f) => f.Filter(current, ctx)).ToList();
}
