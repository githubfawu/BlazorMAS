# Layer: application

Project: `MAS_BlazorWebApp.Application/{AggregateName}/` — references Domain only.

- No EF Core provider code, no HTTP, no Blazor
- Use-case service = interface + implementation; it is the only place that runs business logic (via Domain)
- Persistence abstraction `I{AggregateName}Repository` is defined here
- Return DTOs (`sealed record`), never Domain entities
- Register services in `DependencyInjection.AddApplication(this IServiceCollection services)`

```csharp
public sealed record PlaceOrderRequest(int Quantity);

public interface IOrderService
{
	Task<Guid> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken ct = default);
}

public interface IOrderRepository
{
	Task AddAsync(Order order, CancellationToken ct);
	Task SaveChangesAsync(CancellationToken ct);
}

public sealed class OrderService(IOrderRepository repository, ILogger<OrderService> logger) : IOrderService
{
	public async Task<Guid> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken ct = default)
	{
		var order = Order.Create(new Quantity(request.Quantity));
		await repository.AddAsync(order, ct);
		await repository.SaveChangesAsync(ct);
		logger.LogInformation("Order {OrderId} placed", order.Id);
		return order.Id;
	}
}
```

## Checklist (before reporting)
- [ ] Every interface named in the slice file exists with the exact signature of its `## Skeleton` block (if it has one)
- [ ] Every async method takes and passes on a `CancellationToken`
- [ ] The service is registered in `AddApplication()` if the slice file lists it
- [ ] User input is never logged
