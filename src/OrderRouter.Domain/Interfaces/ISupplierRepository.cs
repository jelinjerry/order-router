using OrderRouter.Domain.Entities;

namespace OrderRouter.Domain.Interfaces;

public interface ISupplierRepository
{
    Task<IReadOnlyList<Supplier>> GetAllAsync();
}