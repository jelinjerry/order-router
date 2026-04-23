namespace OrderRouter.Infrastructure.Configuration;

public sealed class DataSourceOptions
{
    public string SuppliersFilePath { get; init; } = string.Empty;
    public string ProductsFilePath { get; init; } = string.Empty;
}
