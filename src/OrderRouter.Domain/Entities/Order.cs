namespace OrderRouter.Domain.Entities;

public sealed class Order
{
    public string OrderId { get; init; } = string.Empty;
    public string CustomerZip { get; init; } = string.Empty;
    public bool MailOrder { get; init; }
    public IReadOnlyList<OrderItem> Items { get; init; } = Array.Empty<OrderItem>();
}