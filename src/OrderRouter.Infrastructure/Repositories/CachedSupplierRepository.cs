using Microsoft.Extensions.Caching.Memory;
using OrderRouter.Domain.Entities;
using OrderRouter.Domain.Interfaces;

namespace OrderRouter.Infrastructure.Repositories;

public sealed class CachedSupplierRepository : ISupplierRepository
{
    private readonly ISupplierRepository _inner;
    private readonly IMemoryCache _cache;
    private const string CacheKey = "all_suppliers";

    public CachedSupplierRepository(CsvSupplierRepository inner, IMemoryCache cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<IReadOnlyList<Supplier>> GetAllAsync()
    {
        return await _cache.GetOrCreateAsync(CacheKey, async entry =>
        {
            // Cache never expires (process lifetime) as per requirement
            entry.AbsoluteExpirationRelativeToNow = null;
            return await _inner.GetAllAsync();
        }) ?? Array.Empty<Supplier>();
    }
}
