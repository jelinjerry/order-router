using OrderRouter.Application.DTOs;
using OrderRouter.Application.Filters;
using OrderRouter.Application.Strategies;
using OrderRouter.Application.UseCases;
using OrderRouter.Application.Validation;
using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;
using Xunit;

namespace OrderRouter.Application.Tests.UseCases;

// ── Stub repositories ─────────────────────────────────────────────────────────

file sealed class StubSupplierRepository : ISupplierRepository
{
    private readonly IReadOnlyList<Supplier> _suppliers;
    public StubSupplierRepository(params Supplier[] suppliers) => _suppliers = suppliers;
    public Task<IReadOnlyList<Supplier>> GetAllAsync() => Task.FromResult(_suppliers);
}

file sealed class StubProductRepository : IProductRepository
{
    private readonly Dictionary<string, Product> _products;

    public StubProductRepository(params Product[] products)
        => _products = products.ToDictionary(p => p.ProductCode);

    public Task<IReadOnlyList<Product>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<Product>>(_products.Values.ToList());

    public Task<Product?> FindByCodeAsync(string productCode)
        => Task.FromResult(_products.GetValueOrDefault(productCode));
}

// ── Helpers ───────────────────────────────────────────────────────────────────

file static class Helpers
{
    public static Supplier MakeSupplier(
        string id, double? score, bool canMailOrder, string[] zips, string[] categories) => new()
    {
        SupplierId = id,
        SupplierName = $"Supplier {id}",
        SatisfactionScore = score,
        CanMailOrder = canMailOrder,
        ServiceZips = zips,
        ServiceZipRanges = Array.Empty<ZipRange>(),
        ProductCategories = categories.Select(c => c.ToLowerInvariant()).ToList()
    };

    public static Product MakeProduct(string code, string category) => new()
        { ProductCode = code, ProductName = code, Category = category };

    public static RouteOrderUseCase BuildUseCase(
        ISupplierRepository supplierRepo,
        IProductRepository productRepo)
    {
        var filters = new ISupplierEligibilityFilter[]
        {
            new ProductCategoryFilter(),
            new GeographicFilter()
        };
        var chain = new EligibilityFilterChain(filters);
        var strategy = new FewestShipmentsStrategy();
        var validator = new OrderValidator();
        return new RouteOrderUseCase(supplierRepo, productRepo, chain, strategy, validator);
    }
}

// ── Tests ─────────────────────────────────────────────────────────────────────

public class RouteOrderUseCaseTests
{
    [Fact]
    public async Task InvalidRequest_ReturnsFeasibleFalse()
    {
        var useCase = Helpers.BuildUseCase(
            new StubSupplierRepository(),
            new StubProductRepository());

        var request = new RouteOrderRequest(
            OrderId: "",           // ← missing
            CustomerZip: "10001",
            MailOrder: false,
            Items: [new OrderItemDto("P1", 1)]);

        var response = await useCase.ExecuteAsync(request);

        Assert.False(response.Feasible);
        Assert.NotEmpty(response.Errors!);
        Assert.Contains("OrderId is required.", response.Errors!);
    }

    [Fact]
    public async Task UnknownProductCode_ReturnsFeasibleFalse()
    {
        var supplier = Helpers.MakeSupplier("SUP-A", 8, false, ["10001"], ["oxygen"]);

        var useCase = Helpers.BuildUseCase(
            new StubSupplierRepository(supplier),
            new StubProductRepository());   // empty → product not found

        var request = new RouteOrderRequest("ORD-X", "10001", false,
            [new OrderItemDto("UNKNOWN", 1)]);

        var response = await useCase.ExecuteAsync(request);

        Assert.False(response.Feasible);
        Assert.Contains(response.Errors!, e => e.Contains("UNKNOWN"));
    }

    [Fact]
    public async Task NoEligibleSupplier_ReturnsFeasibleFalse()
    {
        // Supplier handles "oxygen" but request is in different ZIP with no mail order
        var supplier = Helpers.MakeSupplier("SUP-A", 8, false, ["99999"], ["oxygen"]);
        var product = Helpers.MakeProduct("OX-001", "oxygen");

        var useCase = Helpers.BuildUseCase(
            new StubSupplierRepository(supplier),
            new StubProductRepository(product));

        var request = new RouteOrderRequest("ORD-X", "10001", false,
            [new OrderItemDto("OX-001", 1)]);

        var response = await useCase.ExecuteAsync(request);

        Assert.False(response.Feasible);
        Assert.Contains(response.Errors!, e => e.Contains("OX-001"));
    }

    [Fact]
    public async Task ORD001_LocalNYC_RoutesFeasible()
    {
        // ZIP 10015, local delivery, 2 items: wheelchair + oxygen
        var supplier = Helpers.MakeSupplier("SUP-NYC", 9, false, ["10015"], ["wheelchair", "oxygen"]);
        var wc = Helpers.MakeProduct("WC-STD-001", "wheelchair");
        var ox = Helpers.MakeProduct("OX-PORT-024", "oxygen");

        var useCase = Helpers.BuildUseCase(
            new StubSupplierRepository(supplier),
            new StubProductRepository(wc, ox));

        var request = new RouteOrderRequest("ORD-001", "10015", false,
        [
            new OrderItemDto("WC-STD-001", 1),
            new OrderItemDto("OX-PORT-024", 1)
        ]);

        var response = await useCase.ExecuteAsync(request);

        Assert.True(response.Feasible);
        Assert.NotNull(response.Routing);
        Assert.Single(response.Routing!);
        Assert.Equal(2, response.Routing![0].Items.Count);
    }

    [Fact]
    public async Task ORD002_Houston_MultiCategory_RoutesFeasible()
    {
        // ZIP 77059, 4 items across 4 categories — 2 suppliers split the load
        var supA = Helpers.MakeSupplier("SUP-HOU-A", 8, false, ["77059"], ["hospital bed", "patient lift"]);
        var supB = Helpers.MakeSupplier("SUP-HOU-B", 9, false, ["77059"], ["commode", "blood pressure monitor"]);

        var hb   = Helpers.MakeProduct("HB-FULL-003",  "hospital bed");
        var pl   = Helpers.MakeProduct("PL-ELEC-009",  "patient lift");
        var cm   = Helpers.MakeProduct("CM-DLXE-011",  "commode");
        var bp   = Helpers.MakeProduct("BP-AUTO-021",  "blood pressure monitor");

        var useCase = Helpers.BuildUseCase(
            new StubSupplierRepository(supA, supB),
            new StubProductRepository(hb, pl, cm, bp));

        var request = new RouteOrderRequest("ORD-002", "77059", false,
        [
            new OrderItemDto("HB-FULL-003", 1),
            new OrderItemDto("PL-ELEC-009", 1),
            new OrderItemDto("CM-DLXE-011", 1),
            new OrderItemDto("BP-AUTO-021", 1)
        ]);

        var response = await useCase.ExecuteAsync(request);

        Assert.True(response.Feasible);
        Assert.NotNull(response.Routing);
        Assert.Equal(4, response.Routing!.SelectMany(a => a.Items).Count());
    }

    [Fact]
    public async Task ORD003_Boston_MailOrder_RoutesFeasible()
    {
        // ZIP 02130, mail order, CPAP items from a mail-order supplier
        var supplier = Helpers.MakeSupplier("SUP-MAIL", 8, true, Array.Empty<string>(),
            ["cpap", "cpap mask", "nebulizer"]);

        var cp1 = Helpers.MakeProduct("CP-AUTO-015", "cpap");
        var cp2 = Helpers.MakeProduct("CP-MSK-016",  "cpap mask");
        var nb  = Helpers.MakeProduct("NB-COMP-020", "nebulizer");

        var useCase = Helpers.BuildUseCase(
            new StubSupplierRepository(supplier),
            new StubProductRepository(cp1, cp2, nb));

        var request = new RouteOrderRequest("ORD-003", "02130", true,
        [
            new OrderItemDto("CP-AUTO-015", 1),
            new OrderItemDto("CP-MSK-016",  1),
            new OrderItemDto("NB-COMP-020", 1)
        ]);

        var response = await useCase.ExecuteAsync(request);

        Assert.True(response.Feasible);
        Assert.NotNull(response.Routing);
        Assert.Equal(3, response.Routing!.SelectMany(a => a.Items).Count());
    }
}
