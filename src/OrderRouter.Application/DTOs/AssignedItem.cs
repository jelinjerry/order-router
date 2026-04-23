using OrderRouter.Domain.Enums;

namespace OrderRouter.Application.DTOs;

public sealed record AssignedItem(
    string ProductCode,
    int Quantity,
    string Category,
    FulfillmentMode FulfillmentMode);
