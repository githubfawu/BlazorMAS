---
name: unit-testing
description: "Unit Testing Skill: MSTest patterns for Clean Architecture Blazor projects — Domain, Application (hand-written fakes), Infrastructure (EF Core SQLite in-memory) and optional bUnit component tests."
license: MIT
metadata:
  version: 3.0.0
  author: Orchestrator Team
  purpose: "MSTest-based test generation from UC/EC requirements"
---

# Unit Testing Skill (MSTest)

## Project Setup
```powershell
dotnet new mstest -n MAS_BlazorWebApp.Application.Tests -f net10.0
dotnet sln MAS_BlazorWebApp.slnx add MAS_BlazorWebApp.Application.Tests
dotnet add MAS_BlazorWebApp.Application.Tests reference MAS_BlazorWebApp.Application
```
Infrastructure tests additionally need `Microsoft.EntityFrameworkCore.Sqlite`; component tests `bunit`.

## Naming
`{Aggregate}_{UCid|ECid}_{Scenario}_{Expected}` — e.g. `Order_EC01_PlaceOrder_WithoutItems_ThrowsOrderEmptyException`.

## Domain Test
```csharp
[TestClass]
public sealed class OrderTests
{
	[TestMethod]
	public void Order_EC01_Create_WithoutItems_ThrowsOrderEmptyException()
	{
		// Arrange
		var lines = Array.Empty<OrderLine>();

		// Act & Assert
		Assert.ThrowsExactly<OrderEmptyException>(() => Order.Create(lines));
	}
}
```

## Application Test with Fake
```csharp
internal sealed class FakeOrderRepository : IOrderRepository
{
	public List<Order> Saved { get; } = [];
	public Task AddAsync(Order order, CancellationToken ct) { Saved.Add(order); return Task.CompletedTask; }
}

[TestClass]
public sealed class OrderServiceTests
{
	private FakeOrderRepository _repository = null!;
	private OrderService _sut = null!;

	[TestInitialize]
	public void Setup()
	{
		_repository = new FakeOrderRepository();
		_sut = new OrderService(_repository, NullLogger<OrderService>.Instance);
	}

	[TestMethod]
	public async Task Order_UC01_PlaceOrder_WithValidItems_PersistsOrder()
	{
		// Arrange
		var dto = new PlaceOrderDto([new("SKU-1", 2)]);

		// Act
		var id = await _sut.PlaceOrderAsync(dto, CancellationToken.None);

		// Assert
		Assert.AreEqual(1, _repository.Saved.Count);
		Assert.AreEqual(id, _repository.Saved[0].Id);
	}
}
```

## Infrastructure Test (SQLite in-memory)
```csharp
[TestClass]
public sealed class OrderRepositoryTests
{
	private SqliteConnection _connection = null!;
	private AppDbContext _context = null!;

	[TestInitialize]
	public void Setup()
	{
		_connection = new SqliteConnection("DataSource=:memory:");
		_connection.Open();
		var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
		_context = new AppDbContext(options);
		_context.Database.EnsureCreated();
	}

	[TestCleanup]
	public void Cleanup()
	{
		_context.Dispose();
		_connection.Dispose();
	}
}
```

## Optional bUnit Component Test
```csharp
[TestClass]
public sealed class PlaceOrderPageTests : Bunit.BunitContext
{
	[TestMethod]
	public void Order_UC01_PlaceOrderPage_Renders_SubmitButton()
	{
		Services.AddSingleton<IOrderService>(new FakeOrderService());
		var cut = Render<PlaceOrder>();
		Assert.IsNotNull(cut.Find("button[type=submit]"));
	}
}
```

## Rules
- Arrange/Act/Assert comments; one behaviour per test
- No shared mutable state; `[TestInitialize]` per test
- `async Task` only; no `.Result`/`.Wait()`
- No mocking library without user approval; prefer fakes
- Inject `TimeProvider` for time-dependent logic
- Never `[Ignore]` to get a green build
- Run: `dotnet test MAS_BlazorWebApp.slnx`
