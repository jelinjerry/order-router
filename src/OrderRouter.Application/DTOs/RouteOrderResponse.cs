namespace OrderRouter.Application.DTOs;

public sealed record RouteOrderResponse(
    bool Feasible,
    IReadOnlyList<SupplierAssignment>? Routing = null,
    IReadOnlyList<string>? Errors = null);
