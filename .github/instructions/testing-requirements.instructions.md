---
description: 'Testing requirements: MSTest, naming from UC/EC IDs, fakes, SQLite in-memory'
applyTo: '**/*.Tests/**/*.cs'
---

# Testing Requirements

> Details and patterns: [unit-testing skill](../skills/unit-testing/SKILL.md)

## Framework
- **MSTest** (`MSTest.Sdk` or `dotnet new mstest -f net10.0`); one test project per layer: `MAS_BlazorWebApp.{Layer}.Tests`
- bUnit optional for Blazor component tests in `MAS_BlazorWebApp.Tests`
- Mocking libraries (Moq, NSubstitute, …) only with user approval — default are hand-written fakes in `Fakes/`

## Naming
- Test class: `{ClassUnderTest}Tests`, `[TestClass]`, `sealed`
- Test method: `{Aggregate}_{UCid}_{Scenario}_{Expected}` (e.g. `Order_UC01_PlaceOrder_WithValidItems_ReturnsOrderId`)

## Structure
- Every test has `// Arrange`, `// Act`, `// Assert`
- `[TestInitialize]` creates fresh instances — no shared mutable state
- `async Task` tests; never `async void`, `.Result` or `.Wait()`
- Assertions: `Assert.AreEqual`, `Assert.IsTrue`, `Assert.IsNotNull`, `Assert.ThrowsExactlyAsync<T>`
- Loggers: `NullLogger<T>.Instance`; time: inject `TimeProvider`

## Coverage
- Every UC-* and EC-* of a slice has at least one test
- Domain: invariants and value-object validation
- Application: service behaviour against fakes
- Infrastructure: EF Core mappings/repositories with SQLite in-memory (`DataSource=:memory:`, connection kept open)
- Never `[Ignore]` tests to get a green run

## Run
- `dotnet test MAS_BlazorWebApp.slnx`
