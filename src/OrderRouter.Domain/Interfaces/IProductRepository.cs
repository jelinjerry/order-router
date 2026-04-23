using OrderRouter.Domain.Entities;

namespace OrderRouter.Domain.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> FindByCodeAsync(string productCode);
}