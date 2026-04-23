using Microsoft.Extensions.Options;
using OrderRouter.Infrastructure.Configuration;
using OrderRouter.Infrastructure.Repositories;
using Xunit;

namespace OrderRouter.Infrastructure.Tests.Repositories;

public class CsvSupplierRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_LoadsSuppliersCorrectly()
    {
        // Arrange
        var options = Options.Create(new DataSourceOptions
        {
            SuppliersFilePath = "../../../../../data/suppliers.csv"
        });
        var repository = new CsvSupplierRepository(options);

        // Act
        var suppliers = await repository.GetAllAsync();

        // Assert
        Assert.NotEmpty(suppliers);
        
        // Spot check SUP-001
        var sup001 = suppliers.FirstOrDefault(s => s.SupplierId == "SUP-001");
        Assert.NotNull(sup001);
        Assert.Equal("Local Medical Supply Co", sup001.SupplierName);
        Assert.Contains("11410", sup001.ServiceZips);
        Assert.Contains("knee scooter", sup001.ProductCategories);
        Assert.Equal(7, sup001.SatisfactionScore);
        Assert.True(sup001.CanMailOrder);

        // Spot check SUP-002 (large range)
        var sup002 = suppliers.FirstOrDefault(s => s.SupplierId == "SUP-002");
        Assert.NotNull(sup002);
        Assert.Empty(sup002.ServiceZips);
        Assert.Single(sup002.ServiceZipRanges);
        Assert.Equal(100, sup002.ServiceZipRanges[0].Start);
        Assert.Equal(99999, sup002.ServiceZipRanges[0].End);

        // Spot check SUP-003 (no ratings yet)
        var sup003 = suppliers.FirstOrDefault(s => s.SupplierId == "SUP-003");
        Assert.NotNull(sup003);
        Assert.Null(sup003.SatisfactionScore);
    }
}
