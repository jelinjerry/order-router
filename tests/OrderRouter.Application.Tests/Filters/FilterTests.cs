using OrderRouter.Application.Filters;
using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;
using Xunit;

namespace OrderRouter.Application.Tests.Filters;

public class ProductCategoryFilterTests
{
    private readonly ProductCategoryFilter _filter = new();

    private static Supplier MakeSupplier(params string[] categories) => new()
    {
        SupplierId = "SUP-TEST",
        SupplierName = "Test Supplier",
        ProductCategories = categories.Select(c => c.ToLowerInvariant()).ToList(),
        ServiceZips = Array.Empty<string>(),
        ServiceZipRanges = Array.Empty<ZipRange>()
    };

    private static EligibilityContext MakeCtx(string category) =>
        new("10001", false, category);

    [Fact]
    public void ProductCategoryFilter_RemovesNonMatchingSuppliers()
    {
        // Supplier handles "wheelchair", order item category is "oxygen" → removed
        var supplier = MakeSupplier("wheelchair");
        var result = _filter.Filter([supplier], MakeCtx("oxygen")).ToList();

        Assert.Empty(result);
    }

    [Fact]
    public void ProductCategoryFilter_KeepsMatchingSuppliers()
    {
        // Supplier handles "oxygen", order item category is "oxygen" → kept
        var supplier = MakeSupplier("oxygen");
        var result = _filter.Filter([supplier], MakeCtx("oxygen")).ToList();

        Assert.Single(result);
        Assert.Equal("SUP-TEST", result[0].SupplierId);
    }
}

public class GeographicFilterTests
{
    private readonly GeographicFilter _filter = new();

    private static Supplier MakeLocalSupplier(string zip) => new()
    {
        SupplierId = "SUP-LOCAL",
        SupplierName = "Local Supplier",
        ProductCategories = Array.Empty<string>(),
        ServiceZips = [zip],
        ServiceZipRanges = Array.Empty<ZipRange>(),
        CanMailOrder = false
    };

    private static Supplier MakeMailOrderOnlySupplier() => new()
    {
        SupplierId = "SUP-MAIL",
        SupplierName = "Mail Order Supplier",
        ProductCategories = Array.Empty<string>(),
        ServiceZips = Array.Empty<string>(),
        ServiceZipRanges = Array.Empty<ZipRange>(),
        CanMailOrder = true
    };

    [Fact]
    public void GeographicFilter_LocalOnly_ExcludesMailOrderOnlySupplier()
    {
        // mailOrder=false; supplier only reachable by mail → removed
        var supplier = MakeMailOrderOnlySupplier();
        var ctx = new EligibilityContext("10001", false, "oxygen");
        var result = _filter.Filter([supplier], ctx).ToList();

        Assert.Empty(result);
    }

    [Fact]
    public void GeographicFilter_MailOrder_IncludesMailOrderSupplier()
    {
        // mailOrder=true; supplier CanMailOrder=true → kept even if ZIP mismatch
        var supplier = MakeMailOrderOnlySupplier();
        var ctx = new EligibilityContext("99999", true, "oxygen");
        var result = _filter.Filter([supplier], ctx).ToList();

        Assert.Single(result);
        Assert.Equal("SUP-MAIL", result[0].SupplierId);
    }

    [Fact]
    public void GeographicFilter_LocalOnly_IncludesLocalSupplier()
    {
        // Supplier serves the customer ZIP → kept
        var supplier = MakeLocalSupplier("10001");
        var ctx = new EligibilityContext("10001", false, "oxygen");
        var result = _filter.Filter([supplier], ctx).ToList();

        Assert.Single(result);
        Assert.Equal("SUP-LOCAL", result[0].SupplierId);
    }
}
