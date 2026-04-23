using System.Collections.Concurrent;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Options;
using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;
using OrderRouter.Infrastructure.Configuration;

namespace OrderRouter.Infrastructure.Repositories;

public sealed class CsvProductRepository : IProductRepository
{
    private readonly DataSourceOptions _options;
    private readonly ConcurrentDictionary<string, Product> _cache = new();
    private bool _isLoaded;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public CsvProductRepository(IOptions<DataSourceOptions> options)
    {
        _options = options.Value;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync()
    {
        await EnsureLoadedAsync();
        return _cache.Values.ToList();
    }

    public async Task<Product?> FindByCodeAsync(string productCode)
    {
        await EnsureLoadedAsync();
        return _cache.GetValueOrDefault(productCode);
    }

    private async Task EnsureLoadedAsync()
    {
        if (_isLoaded) return;

        await _lock.WaitAsync();
        try
        {
            if (_isLoaded) return;

            if (!File.Exists(_options.ProductsFilePath))
            {
                _isLoaded = true;
                return;
            }

            using var reader = new StreamReader(_options.ProductsFilePath);
            using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                PrepareHeaderForMatch = args => args.Header.ToLowerInvariant()
            });

            csv.Context.RegisterClassMap<ProductMap>();

            await foreach (var record in csv.GetRecordsAsync<Product>())
            {
                if (!string.IsNullOrWhiteSpace(record.ProductCode))
                {
                    _cache[record.ProductCode] = record;
                }
            }

            _isLoaded = true;
        }
        finally
        {
            _lock.Release();
        }
    }

    private sealed class ProductMap : ClassMap<Product>
    {
        public ProductMap()
        {
            Map(m => m.ProductCode).Name("product_code");
            Map(m => m.ProductName).Name("product_name");
            Map(m => m.Category).Name("category");
        }
    }
}
