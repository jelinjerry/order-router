# Order Router — AI Prompts Used

> A chronological record of every prompt submitted to the AI assistant during the design and scaffolding of this project. 
---

## Prompt 1 — Initial Architecture Design
```
Design a robust, maintainable .NET solution for an order routing system based
on the provided requirements document. Create a step-by-step implementation plan that strictly adheres to SOLID, DRY, and Onion architecture, and use Strategy pattern for optimization strategies and Chain of Responsibility for filtering logic effectively.Use Repository design pattern for data access.Use Decorator pattern to add caching and logging to the filters.Do not use Entity Framework or any ORM.
```

---

## Prompt 2 — Refine & Complete the Architecture
```
Create a maintainable .NET service for routing multi-item orders to suppliers, that can handle complex, prioritized routing logic based on product capabilities, geography, mail-order eligibility, and supplier quality.
```
---

## Prompt 3 — Scaffold the Folder Structure
```
Based on the instructions provided and following Onion Layered Architecture create the folder structure inside RouteEngine folder required to implement the solution.Do not create any files just create the folder structure.
```
## Prompt 4 — Implement Domain Layer
```
Implement all files in Src/OrderRouter.Domain/:
  - Entities/Supplier.cs
  - Entities/Product.cs
  - Entities/Order.cs
  - Entities/OrderItem.cs
  - Enums/FulfillmentMode.cs
  - Interfaces/ISupplierRepository.cs
  - Interfaces/IProductRepository.cs
  - Interfaces/ISupplierEligibilityFilter.cs
  - Interfaces/IRoutingStrategy.cs

All entities must use init-only properties and be immutable.
SatisfactionScore is double? (null = no ratings).
ServesZip() and HandlesCategory() are helper methods on Supplier.
```
---

## Prompt 5 — Implement ZIP Range Expander
```
Implement Src/OrderRouter.Infrastructure/Parsing/ZipRangeExpander.cs

Rules:
- Split on comma, trim.
- If token matches DDDDD-DDDDD and range ≤ 500: expand to string list.
- If range > 500: store as ZipRange struct { Start, End } and check with Contains().
- Never expand "00100-99999".

Also write ZipRangeExpanderTests.cs in Tests/OrderRouter.Infrastructure.Tests/Parsing/
covering: single ZIP, small range, large range, mixed input.
```
---
## Prompt 6 — Infrastructure: CSV Repositories
```
Implement the three repository classes in
Src/OrderRouter.Infrastructure/Repositories/ 
1. CsvSupplierRepository (uses CsvHelper, handles "suplier_name",
   "no ratings yet" → null, zip ranges via ZipRangeExpander,
   comma-delimited categories, yes/no → bool).
2. CsvProductRepository (Dictionary<string,Product> for O(1) lookup).
3. CachedSupplierRepository (Decorator over CsvSupplierRepository using IMemoryCache).

Also implement Configuration/DataSourceOptions.cs.
```
---

## Prompt 7 — Application Layer: DTOs
```
Implement all DTO record types in Src/OrderRouter.Application/DTOs/
OrderItemDto, RouteOrderRequest, SupplierAssignment, AssignedItem,
RouteOrderResponse, EligibilityContext, RoutingPlan.
```
---

## Prompt 8 — Application Layer: Eligibility Filters
```
Implement the Chain of Responsibility filter classes in
Src/OrderRouter.Application/Filters/ 
- ProductCategoryFilter.cs
- GeographicFilter.cs
- EligibilityFilterChain.cs

Also write unit tests in Tests/OrderRouter.Application.Tests/Filters/
for all 5 test cases listed below.

Test Cases:
1. ProductCategoryFilter_RemovesNonMatchingSuppliers
2. ProductCategoryFilter_KeepsMatchingSuppliers
3. GeographicFilter_LocalOnly_ExcludesMailOrderOnlySupplier
4. GeographicFilter_MailOrder_IncludesMailOrderSupplier
5. GeographicFilter_LocalOnly_IncludesLocalSupplier
```
---

## Prompt 9 — Application Layer: Routing Strategies
```
Implement the two routing strategy classes in
Src/OrderRouter.Application/Strategies/ 
- FewestShipmentsStrategy.cs (greedy algorithm, tie-breaker: score → local → id)
- HighestRatingStrategy.cs

Write unit tests in Tests/OrderRouter.Application.Tests/Strategies/
for all 5 test cases listed.

Test Cases:
1. FewestShipments_SingleSupplierCoversAllItems
2. FewestShipments_FallsBackToMultiSupplier
3. FewestShipments_TieBreakByScore
4. FewestShipments_TieBreakLocalOverMail
5. FewestShipments_NullScoreTreatedAsLowest
```

## Prompt 10 — Application Layer: Validation & Use Case
```
Implement OrderValidator.cs and RouteOrderUseCase.cs in
Src/OrderRouter.Application/ 

OrderValidator rules (return IReadOnlyList<string> errors):
- OrderId required
- CustomerZip must be 5 digits
- Items not null/empty
- Quantity >= 1
- No duplicate ProductCodes

RouteOrderUseCase pipeline:
1. Validate → return infeasible if errors.
2. Load all suppliers.
3. For each item: resolve product, run filter chain, flag infeasible if 0 candidates.
4. Run IRoutingStrategy.Build.
5. Map to RouteOrderResponse.

Write integration-style tests in Tests/OrderRouter.Application.Tests/UseCases/.

Test Cases:
1. OrderValidator_AllValid
2. OrderValidator_InvalidOrderId
3. OrderValidator_InvalidZip
4. OrderValidator_EmptyItems
5. OrderValidator_ZeroQuantity
6. OrderValidator_DuplicateProduct
```

## Prompt 11 — Application Layer: Validation & Use Case
```
Implement OrderValidator.cs and RouteOrderUseCase.cs in
Src/OrderRouter.Application/ .

OrderValidator rules (return IReadOnlyList<string> errors):
- OrderId required
- CustomerZip must be 5 digits
- Items not null/empty
- Quantity >= 1
- No duplicate ProductCodes

RouteOrderUseCase pipeline:
1. Validate → return infeasible if errors.
2. Load all suppliers.
3. For each item: resolve product, run filter chain, flag infeasible if 0 candidates.
4. Run IRoutingStrategy.Build.
5. Map to RouteOrderResponse.

Write integration-style tests in Tests/OrderRouter.Application.Tests/UseCases/.
```



## Prompt 12 — API Layer & DI Composition
```
Implement the API layer
- Src/OrderRouter.Api/Controllers/OrderRoutingController.cs
  (POST /api/route, always returns HTTP 200)
- Src/OrderRouter.Api/Middleware/GlobalExceptionMiddleware.cs
  (catches unhandled exceptions, returns HTTP 500 JSON)
- Update Src/OrderRouter.Api/Program.cs with the full DI composition root
  (singletons for repos, transients for filters/strategy/use case,
   IMemoryCache, DataSourceOptions from config)
- Add DataSource section to appsettings.json
```

---

## Prompt 13 — End-to-End Smoke Tests
```
Run the application with `dotnet run --project Src/OrderRouter.Api` and
execute the three smoke tests
(ORD-001 ZIP 10015, ORD-002 ZIP 77059, ORD-003 ZIP 02130 mail order).
All three must return "feasible": true with valid routing assignments.
Fix any issues found.
```
---

## Prompt 14 — Testing Implementation
```
Implement comprehensive unit and integration tests for the Order Routing solution:

1. Domain Tests
   - Tests/OrderRouter.Domain.Tests/
   - Test entity validation and helper methods (ServesZip, HandlesCategory)

2. Infrastructure Tests
   - Tests/OrderRouter.Infrastructure.Tests/
   - ZipRangeExpander tests (single ZIP, small range, large range, mixed input)
   - CsvSupplierRepository tests with mock CSV data
   - CsvProductRepository tests
   - CachedSupplierRepository decorator tests

3. Application Tests
   - Tests/OrderRouter.Application.Tests/
   - Filter tests (ProductCategoryFilter, GeographicFilter)
   - Strategy tests (FewestShipmentsStrategy, HighestRatingStrategy)
   - Validation tests (OrderValidator)
   - Integration tests for RouteOrderUseCase with mock dependencies

4. API Tests
   - Tests/OrderRouter.Api.Tests/
   - Integration tests for OrderRoutingController with real dependencies

All tests must use xUnit, Moq, and FluentAssertions. Follow Arrange-Act-Assert pattern.
Run all tests and fix any failures.
```
## Prompt 15 —Verify Testing Implementation
```
{
  "order_id": "ORD-001",
  "customer_zip": "10015",
  "mail_order": false,
  "items": [
    { "product_code": "WC-STD-001", "quantity": 1 },
    { "product_code": "OX-PORT-024", "quantity": 1 }
  ]
} 
For  the above given request without considering code tell me the best supplier who matches the  below rules 
1. Accepts an order with multiple line items
2. Reads supplier and product data from the provided CSV files
3. Implements routing logic that considers:
a. Product capabilities: Can the supplier fulfill this product category?
b. Geographic coverage: Does the supplier serve this ZIP code? (unless
mail_order is true)
c. Mail order eligibility: If order allows mail order, consider suppliers with
can_mail_order=y
d. Customer experience: Minimize number of shipments when possible
e. Quality considerations: Factor in customer satisfaction scores
4. Returns a routing decision showing which items go to which suppliers 
5.When an order’s `mail_order` attribute is false, only route to suppliers serving the
customer's ZIP code. When `mail_order` is true, any supplier with can_mail_order? = "y" is
eligible regardless of ZIP code.
Consider suppliers.csv and products.csv in the data folder
```
## Output
```
Analysis and Logic:
Product Capabilities: SUP-0636 is one of the few suppliers that fulfills both the wheelchair and oxygen categories.
Geographic Coverage: Since mail_order is false, the supplier must serve ZIP 10015. SUP-0636 lists its service area as 00100-99999, which encompasses the customer's ZIP code.
Customer Experience (Minimize Shipments): By selecting SUP-0636, the entire order can be fulfilled in a single shipment. This is prioritized over splitting the order across multiple high-scoring specialty suppliers.
Quality Considerations: Among the suppliers capable of fulfilling the entire order (both categories) and serving ZIP 10015, SUP-0636 has the highest customer satisfaction score (6.8).
Comparison: Other single-shipment candidates for this order include SUP-0810 (Score: 6.0), SUP-030 (Score: 6.0), and SUP-0460 (Score: 5.3).
While splitting the order (e.g., Oxygen from SUP-002 with a score of 8.0 and Wheelchair from SUP-0908 with a score of 10.0) would result in a higher average quality score, the requirement to minimize number of shipments when possible makes the single-supplier solution the best match for the rules.
Final Decision: All items are routed to SUP-0636 for a unified delivery experience
 
Swagger Output:
```
{
  "feasible": true,
  "routing": [
    {
      "supplier_id": "SUP-0636",
      "supplier_name": "Care Supply Corp #636",
      "items": [
        {
          "product_code": "WC-STD-001",
          "quantity": 1,
          "category": "wheelchair",
          "fulfillment_mode": "local"
        },
        {
          "product_code": "OX-PORT-024",
          "quantity": 1,
          "category": "oxygen",
          "fulfillment_mode": "local"
        }
      ]
    }
  ],
  "errors": null
}
```
Error Response Swagger Output:
```
{
  "feasible": false,
  "routing": null,
  "errors": [
    "CustomerZip must be a 5-digit ZIP code."
  ]
}


```
---
