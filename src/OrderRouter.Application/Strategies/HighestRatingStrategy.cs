using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Enums;
using OrderRouter.Domain.Interfaces;

namespace OrderRouter.Application.Strategies;

/// <summary>
/// Rush-order routing strategy — assigns the highest-rated eligible supplier
/// to each item independently. May produce up to N shipments for N items.
/// </summary>
public sealed class HighestRatingStrategy : IRoutingStrategy
{
    public RoutingPlan Build(
        IReadOnlyList<(OrderItem Item, Product Product, IReadOnlyList<Supplier> Eligible)> perItemEligible)
    {
        // Group assignments by supplier so that one supplier handling multiple
        // items appears as a single SupplierAssignment entry.
        var grouped = new Dictionary<string, (Supplier Supplier, List<AssignedItem> Items)>();

        foreach (var (item, product, eligible) in perItemEligible)
        {
            if (eligible.Count == 0)
                throw new InvalidOperationException($"No eligible supplier for product {item.ProductCode}.");

            var best = FewestShipmentsStrategy.PickBest(eligible, customerZip: null);
            var mode = best.ServiceZips.Count > 0 || best.ServiceZipRanges.Count > 0
                ? FulfillmentMode.Local
                : FulfillmentMode.MailOrder;

            var assignedItem = new AssignedItem(item.ProductCode, item.Quantity, product.Category, mode);

            if (!grouped.TryGetValue(best.SupplierId, out var entry))
            {
                entry = (best, []);
                grouped[best.SupplierId] = entry;
            }
            entry.Items.Add(assignedItem);
        }

        var assignments = grouped.Values
            .Select(e => new SupplierAssignment(e.Supplier.SupplierId, e.Supplier.SupplierName, e.Items))
            .ToList();

        return new RoutingPlan(assignments);
    }
}
