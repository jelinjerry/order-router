namespace OrderRouter.Domain.Entities;

public sealed class OrderItem
{
    public string ProductCode { get; init; } = string.Empty;
    public int Quantity { get; init; }
}