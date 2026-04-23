using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Enums;

namespace OrderRouter.Domain.Interfaces;

public interface IRoutingStrategy
{
    RoutingPlan Build(
        IReadOnlyList<(OrderItem Item, Product Product, IReadOnlyList<Supplier> Eligible)> eligible
    );
}

public record RoutingPlan(
    IReadOnlyList<SupplierAssignment> Assignments
);

public record SupplierAssignment(
    string SupplierId,
    string SupplierName,
    IReadOnlyList<AssignedItem> Items
);

public record AssignedItem(
    string ProductCode,
    int Quantity,
    string Category,
    FulfillmentMode FulfillmentMode
);