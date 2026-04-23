using System.Text.RegularExpressions;
using OrderRouter.Application.DTOs;

namespace OrderRouter.Application.Validation;

public sealed class OrderValidator
{
    private static readonly Regex ZipRegex = new(@"^\d{5}$", RegexOptions.Compiled);

    public IReadOnlyList<string> Validate(RouteOrderRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.OrderId))
            errors.Add("OrderId is required.");

        if (!ZipRegex.IsMatch(request.CustomerZip ?? string.Empty))
            errors.Add("CustomerZip must be a 5-digit ZIP code.");

        if (request.Items is null || request.Items.Count == 0)
        {
            errors.Add("Order must contain at least one item.");
        }
        else
        {
            if (request.Items.Any(item => item.Quantity < 1))
                errors.Add("Item quantity must be at least 1.");

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (request.Items.Any(item => !seen.Add(item.ProductCode)))
                errors.Add("Duplicate product codes are not allowed.");
        }

        return errors;
    }
}
