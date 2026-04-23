namespace OrderRouter.Application.DTOs;

public sealed record SupplierAssignment(
    string SupplierId,
    string SupplierName,
    IReadOnlyList<AssignedItem> Items);
