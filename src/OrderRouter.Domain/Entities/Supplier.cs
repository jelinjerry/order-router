namespace OrderRouter.Domain.Entities;

public sealed class Supplier
{
    public string SupplierId { get; init; } = string.Empty;
    public string SupplierName { get; init; } = string.Empty;
    public IReadOnlyList<string> ServiceZips { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> ProductCategories { get; init; } = Array.Empty<string>();
    public double? SatisfactionScore { get; init; }
    public bool CanMailOrder { get; init; }

    // For large ZIP ranges that weren't expanded
    public IReadOnlyList<ZipRange> ServiceZipRanges { get; init; } = Array.Empty<ZipRange>();

    public bool ServesZip(string zip) =>
        ServiceZips.Contains(zip) ||
        ServiceZipRanges.Any(range => range.Contains(zip));

    public bool HandlesCategory(string category) =>
        ProductCategories.Contains(category.ToLowerInvariant());
}

public readonly record struct ZipRange(int Start, int End)
{
    public bool Contains(string zip)
    {
        return int.TryParse(zip, out var zipCode) && zipCode >= Start && zipCode <= End;
    }
}