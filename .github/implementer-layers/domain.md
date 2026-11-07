# Layer: domain

Project: `MAS_BlazorWebApp.Domain/{AggregateName}/` — references nothing.

- Only pure C# and `System.*` — no EF Core, ASP.NET or Blazor
- Aggregate root enforces all invariants: private setters, static `Create(...)` factory, private parameterless ctor for EF Core
- Value objects: immutable `sealed record`, validated in the constructor
- Domain exceptions inherit from `DomainException : Exception` (create `DomainException` once if missing)

```csharp
public sealed class Order
{
	public Guid Id { get; private set; }
	public Quantity Quantity { get; private set; } = null!;

	private Order() { } // EF Core

	public static Order Create(Quantity quantity) => new() { Id = Guid.NewGuid(), Quantity = quantity };
}

public sealed record Quantity
{
	public int Value { get; }
	public Quantity(int value) => Value = value > 0 ? value : throw new OrderEmptyException();
}

public sealed class OrderEmptyException() : DomainException("An order needs at least one item.");
```

## Checklist (before reporting)
- [ ] Every invariant from the edge cases throws the exception named in the slice file
- [ ] Derived values (categories, bands) are computed from the same (rounded) value that is displayed
- [ ] Records with validation use a constructor body, not a positional record without checks
- [ ] No framework references (`using Microsoft.*` is not allowed)
