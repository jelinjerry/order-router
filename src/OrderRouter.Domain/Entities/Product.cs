namespace OrderRouter.Domain.Entities;

public sealed class Product
{
    public string ProductCode { get; init; } = string.Empty;
    public string ProductName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
}