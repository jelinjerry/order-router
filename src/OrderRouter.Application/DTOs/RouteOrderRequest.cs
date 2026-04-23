namespace OrderRouter.Application.DTOs;

public sealed record RouteOrderRequest(
    string OrderId,
    string CustomerZip,
    bool MailOrder,
    IReadOnlyList<OrderItemDto> Items);
