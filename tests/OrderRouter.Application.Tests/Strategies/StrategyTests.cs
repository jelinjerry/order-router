using OrderRouter.Application.Strategies;
using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;
using Xunit;

namespace OrderRouter.Application.Tests.Strategies;

public class FewestShipmentsStrategyTests
{
    private readonly FewestShipmentsStrategy _strategy = new();

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static Supplier MakeSupplier(
        string id,
        double? score,
        bool canMailOrder = false,
        string[]? zips = null,
        string[]? categories = null) => new()
    {
        SupplierId = id,
        SupplierName = $"Supplier {id}",
        SatisfactionScore = score,
        CanMailOrder = canMailOrder,
        ServiceZips = zips ?? [],
        ServiceZipRanges = [],
        ProductCategories = categories ?? ["oxygen"]
    };

    private static OrderItem MakeItem(string code) => new() { ProductCode = code, Quantity = 1 };
    private static Product MakeProduct(string code, string cat = "oxygen") => new()
        { ProductCode = code, ProductName = code, Category = cat };

    // ── Test cases ────────────────────────────────────────────────────────────

    [Fact]
    public void FewestShipments_SingleSupplierCoversAllItems()
    {
        // One supplier handles both items → single shipment
        var sup = MakeSupplier("SUP-A", score: 8.0, zips: ["10001"]);

        var item1 = MakeItem("P1");
        var item2 = MakeItem("P2");
        var product1 = MakeProduct("P1");
        var product2 = MakeProduct("P2");

        var perItem = new List<(OrderItem, Product, IReadOnlyList<Supplier>)>
        {
            (item1, product1, [sup]),
            (item2, product2, [sup])
        };

        var plan = _strategy.Build(perItem);

        Assert.Single(plan.Assignments);
        Assert.Equal("SUP-A", plan.Assignments[0].SupplierId);
        Assert.Equal(2, plan.Assignments[0].Items.Count);
    }

    [Fact]
    public void FewestShipments_FallsBackToMultiSupplier()
    {
        // SUP-A handles P1 only; SUP-B handles P2 only → 2 shipments
        var supA = MakeSupplier("SUP-A", score: 9.0);
        var supB = MakeSupplier("SUP-B", score: 8.0);

        var item1 = MakeItem("P1");
        var item2 = MakeItem("P2");

        var perItem = new List<(OrderItem, Product, IReadOnlyList<Supplier>)>
        {
            (item1, MakeProduct("P1"), [supA]),
            (item2, MakeProduct("P2"), [supB])
        };

        var plan = _strategy.Build(perItem);

        Assert.Equal(2, plan.Assignments.Count);
        var ids = plan.Assignments.Select(a => a.SupplierId).ToHashSet();
        Assert.Contains("SUP-A", ids);
        Assert.Contains("SUP-B", ids);
    }

    [Fact]
    public void FewestShipments_TieBreakByScore()
    {
        // Both suppliers cover all items; higher score (SUP-B, 9.0) should win
        var supA = MakeSupplier("SUP-A", score: 7.0, zips: ["10001"]);
        var supB = MakeSupplier("SUP-B", score: 9.0, zips: ["10001"]);

        var item = MakeItem("P1");
        var product = MakeProduct("P1");

        var perItem = new List<(OrderItem, Product, IReadOnlyList<Supplier>)>
        {
            (item, product, [supA, supB])
        };

        var plan = _strategy.Build(perItem);

        Assert.Single(plan.Assignments);
        Assert.Equal("SUP-B", plan.Assignments[0].SupplierId);
    }

    [Fact]
    public void FewestShipments_TieBreakLocalOverMail()
    {
        // Same score; SUP-LOCAL serves ZIP directly, SUP-MAIL only via mail order → local wins
        var supLocal = MakeSupplier("SUP-LOCAL", score: 8.0, zips: ["10001"]);
        var supMail  = MakeSupplier("SUP-MAIL",  score: 8.0, canMailOrder: true);

        var item = MakeItem("P1");
        var product = MakeProduct("P1");

        var perItem = new List<(OrderItem, Product, IReadOnlyList<Supplier>)>
        {
            (item, product, [supMail, supLocal])
        };

        // PickBest with customerZip so IsLocal tie-break activates
        var best = FewestShipmentsStrategy.PickBest([supMail, supLocal], customerZip: "10001");

        Assert.Equal("SUP-LOCAL", best.SupplierId);
    }

    [Fact]
    public void FewestShipments_NullScoreTreatedAsLowest()
    {
        // SUP-UNRATED has null score; SUP-RATED has 5.0 → rated supplier wins
        var supUnrated = MakeSupplier("SUP-UNRATED", score: null, zips: ["10001"]);
        var supRated   = MakeSupplier("SUP-RATED",   score: 5.0,  zips: ["10001"]);

        var item = MakeItem("P1");
        var product = MakeProduct("P1");

        var perItem = new List<(OrderItem, Product, IReadOnlyList<Supplier>)>
        {
            (item, product, [supUnrated, supRated])
        };

        var plan = _strategy.Build(perItem);

        Assert.Single(plan.Assignments);
        Assert.Equal("SUP-RATED", plan.Assignments[0].SupplierId);
    }
}
