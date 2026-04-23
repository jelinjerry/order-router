using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;

namespace OrderRouter.Application.Filters;

/// <summary>
/// Chain of Responsibility link 2 — keeps only suppliers that can reach
/// the customer either locally (by ZIP) or via mail order when requested.
/// </summary>
public sealed class GeographicFilter : ISupplierEligibilityFilter
{
    public IEnumerable<Supplier> Filter(IEnumerable<Supplier> suppliers, EligibilityContext ctx)
    {
        if (!ctx.MailOrder)
        {
            // Local-only: supplier must directly serve the customer's ZIP
            return suppliers.Where(s => s.ServesZip(ctx.CustomerZip));
        }

        // Mail order allowed: supplier must serve the ZIP OR support mail order
        return suppliers.Where(s => s.ServesZip(ctx.CustomerZip) || s.CanMailOrder);
    }
}
