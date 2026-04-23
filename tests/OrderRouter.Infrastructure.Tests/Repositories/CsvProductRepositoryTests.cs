using Microsoft.Extensions.Options;
using OrderRouter.Infrastructure.Configuration;
using OrderRouter.Infrastructure.Repositories;
using Xunit;

namespace OrderRouter.Infrastructure.Tests.Repositories;

public class CsvProductRepositoryTests
{
    [Fact]
    public async Task FindByCodeAsync_ReturnsCorrectProduct()
    {
        // Arrange
        var options = Options.Create(new DataSourceOptions
        {
            ProductsFilePath = "../../../../../data/products.csv"
        });
        var repository = new CsvProductRepository(options);

        // Act
        var product = await repository.FindByCodeAsync("WC-STD-001");

        // Assert
        Assert.NotNull(product);
        Assert.Equal("WC-STD-001", product.ProductCode);
        Assert.Equal("Standard Wheelchair", product.ProductName);
        Assert.Equal("wheelchair", product.Category);
    }

    [Fact]
    public async Task FindByCodeAsync_ReturnsNullForUnknownCode()
    {
        // Arrange
        var options = Options.Create(new DataSourceOptions
        {
            ProductsFilePath = "../../../../../data/products.csv"
        });
        var repository = new CsvProductRepository(options);

        // Act
        var product = await repository.FindByCodeAsync("NON-EXISTENT");

        // Assert
        Assert.Null(product);
    }
}
