using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Options;
using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;
using OrderRouter.Infrastructure.Configuration;
using OrderRouter.Infrastructure.Parsing;

namespace OrderRouter.Infrastructure.Repositories;

public sealed class CsvSupplierRepository : ISupplierRepository
{
    private readonly DataSourceOptions _options;
    private readonly ZipRangeExpander _zipExpander;

    public CsvSupplierRepository(IOptions<DataSourceOptions> options)
    {
        _options = options.Value;
        _zipExpander = new ZipRangeExpander();
    }

    public async Task<IReadOnlyList<Supplier>> GetAllAsync()
    {
        if (!File.Exists(_options.SuppliersFilePath))
        {
            return Array.Empty<Supplier>();
        }

        using var reader = new StreamReader(_options.SuppliersFilePath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            PrepareHeaderForMatch = args => args.Header.ToLowerInvariant()
        });

        csv.Context.RegisterClassMap<SupplierMap>();

        var suppliers = new List<Supplier>();
        await foreach (var record in csv.GetRecordsAsync<SupplierRecord>())
        {
            var zipResult = _zipExpander.Parse(record.ServiceZips);
            
            suppliers.Add(new Supplier
            {
                SupplierId = record.SupplierId,
                SupplierName = record.SupplierName,
                ServiceZips = zipResult.ExactZips,
                ServiceZipRanges = zipResult.Ranges,
                ProductCategories = record.ProductCategories
                    .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .Select(c => c.ToLowerInvariant())
                    .ToList(),
                SatisfactionScore = ParseScore(record.SatisfactionScore),
                CanMailOrder = ParseBool(record.CanMailOrder)
            });
        }

        return suppliers;
    }

    private static double? ParseScore(string score)
    {
        if (score.Equals("no ratings yet", StringComparison.OrdinalIgnoreCase))
            return null;

        if (double.TryParse(score, out var result))
            return result;

        return null;
    }

    private static bool ParseBool(string value)
    {
        var normalized = value.Trim().ToLowerInvariant();
        return normalized is "y" or "yes";
    }

    private sealed class SupplierRecord
    {
        public string SupplierId { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string ServiceZips { get; set; } = string.Empty;
        public string ProductCategories { get; set; } = string.Empty;
        public string SatisfactionScore { get; set; } = string.Empty;
        public string CanMailOrder { get; set; } = string.Empty;
    }

    private sealed class SupplierMap : ClassMap<SupplierRecord>
    {
        public SupplierMap()
        {
            Map(m => m.SupplierId).Name("supplier_id");
            Map(m => m.SupplierName).Name("suplier_name");
            Map(m => m.ServiceZips).Name("service_zips");
            Map(m => m.ProductCategories).Name("product_categories");
            Map(m => m.SatisfactionScore).Name("customer_satisfaction_score");
            Map(m => m.CanMailOrder).Name("can_mail_order?");
        }
    }
}
