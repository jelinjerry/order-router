using OrderRouter.Domain.Entities;

namespace OrderRouter.Domain.Interfaces;

public interface ISupplierEligibilityFilter
{
    IEnumerable<Supplier> Filter(IEnumerable<Supplier> suppliers, EligibilityContext ctx);
}

public record EligibilityContext(
    string CustomerZip,
    bool MailOrder,
    string ProductCategory
);