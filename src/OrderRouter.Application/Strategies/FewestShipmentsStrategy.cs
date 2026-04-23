using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Enums;
using OrderRouter.Domain.Interfaces;

namespace OrderRouter.Application.Strategies;

/// <summary>
/// Default routing strategy — tries to fulfil the entire order with a single
/// supplier (fewest shipments). Falls back to a greedy multi-supplier assignment
/// when no single supplier covers all items.
/// </summary>
public sealed class FewestShipmentsStrategy : IRoutingStrategy
{
    public RoutingPlan Build(
        IReadOnlyList<(OrderItem Item, Product Product, IReadOnlyList<Supplier> Eligible)> perItemEligible)
    {
        // ── 1. Try single-supplier fulfilment ──────────────────────────────
        // Intersect all eligible sets to find suppliers that cover every item.
        var allSupplierIds = perItemEligible
            .Select(t => t.Eligible.Select(s => s.SupplierId).ToHashSet())
            .ToList();

        var commonIds = allSupplierIds
            .Skip(1)
            .Aggregate(
                new HashSet<string>(allSupplierIds[0]),
                (acc, set) => { acc.IntersectWith(set); return acc; }
            );

        if (commonIds.Count > 0)
        {
            // Pick the best single supplier using the tie-breaking comparator.
            // Any item's eligible list contains all common suppliers, so use the first.
            var candidates = perItemEligible[0].Eligible
                .Where(s => commonIds.Contains(s.SupplierId))
                .ToList();

            // Determine "local" per supplier for the first item's ZIP context —
            // we need a reference ZIP, which we take from the product lookup.
            // The caller has already resolved eligibility, so we score purely on
            // SatisfactionScore and SupplierId. IsLocal is determined per-item below.
            var best = PickBest(candidates, customerZip: null);

            var assignments = BuildSingleSupplierAssignment(best, perItemEligible);
            return new RoutingPlan(assignments);
        }

        // ── 2. Greedy multi-supplier fallback ─────────────────────────────
        var unassigned = Enumerable.Range(0, perItemEligible.Count).ToList();
        var assignments2 = new List<SupplierAssignment>();

        // Build a mutable per-item eligible lookup (indices into perItemEligible)
        while (unassigned.Count > 0)
        {
            // Most constrained item first (fewest eligible suppliers)
            var mostConstrained = unassigned
                .OrderBy(i => perItemEligible[i].Eligible.Count)
                .ThenBy(i => i)   // determinism
                .First();

            var eligibleForConstrained = perItemEligible[mostConstrained].Eligible;
            if (eligibleForConstrained.Count == 0)
                throw new InvalidOperationException("Routing is infeasible: no eligible supplier for an item.");

            var chosen = PickBest(eligibleForConstrained, customerZip: null);

            // Collect all unassigned items this supplier can cover
            var coveredIndices = unassigned
                .Where(i => perItemEligible[i].Eligible.Any(s => s.SupplierId == chosen.SupplierId))
                .ToList();

            var assignedItems = coveredIndices.Select(i =>
            {
                var (item, product, _) = perItemEligible[i];
                var mode = chosen.CanMailOrder && !chosen.ServesZip(string.Empty)
                    ? FulfillmentMode.MailOrder
                    : FulfillmentMode.Local;
                return new AssignedItem(item.ProductCode, item.Quantity, product.Category, mode);
            }).ToList();

            assignments2.Add(new SupplierAssignment(chosen.SupplierId, chosen.SupplierName, assignedItems));

            foreach (var idx in coveredIndices)
                unassigned.Remove(idx);
        }

        return new RoutingPlan(assignments2);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static IReadOnlyList<SupplierAssignment> BuildSingleSupplierAssignment(
        Supplier supplier,
        IReadOnlyList<(OrderItem Item, Product Product, IReadOnlyList<Supplier> Eligible)> perItemEligible)
    {
        var items = perItemEligible.Select(t =>
        {
            // Local if the supplier directly serves some known ZIP; otherwise MailOrder.
            // Since we don't have the customer ZIP here, use CanMailOrder as heuristic.
            var mode = supplier.ServiceZips.Count > 0 || supplier.ServiceZipRanges.Count > 0
                ? FulfillmentMode.Local
                : FulfillmentMode.MailOrder;
            return new AssignedItem(t.Item.ProductCode, t.Item.Quantity, t.Product.Category, mode);
        }).ToList();

        return [new SupplierAssignment(supplier.SupplierId, supplier.SupplierName, items)];
    }

    /// <summary>
    /// Picks the best supplier from <paramref name="candidates"/> using the
    /// shared tie-breaking comparator: Score DESC → IsLocal → SupplierId ASC.
    /// </summary>
    public static Supplier PickBest(IReadOnlyList<Supplier> candidates, string? customerZip)
    {
        return candidates
            .OrderByDescending(s => s.SatisfactionScore ?? 0.0)
            .ThenBy(s => customerZip != null && s.ServesZip(customerZip) ? 0 : 1)
            .ThenBy(s => s.SupplierId, StringComparer.Ordinal)
            .First();
    }
}
