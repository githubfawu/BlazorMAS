---
name: slice-verticals
description: "Vertical Slice Planning Skill: Decompose features into thin vertical slices spanning all Clean Architecture layers (Domain → Application → Infrastructure → UI → Tests) for the Blazor Interactive Server app. DDD naming from requirements.md glossary. Each slice derived from one or more UC-* use cases."
license: MIT
metadata:
  version: 3.0.0
  author: Orchestrator Team
  purpose: "Vertical slice decomposition for Clean Architecture + DDD Blazor projects (EF Core SQLite, MSTest)"
---

# Vertical Slice Skill

## Principles
- A slice delivers one user-visible capability end-to-end and is independently buildable and testable.
- Slices derive from UC-* IDs in `docs/_work/requirements.md`; every EC-* is covered by at least one test.
- Names (aggregates, value objects, services, pages) come 1:1 from the DDD glossary.
- Slices are thin: exactly one use case per slice; split further by happy path vs. edge cases if the size limits are exceeded.
- Each layer of a slice is implemented in its own implementer call (fresh context, small local LLM) — so every layer lists its exact file paths.

## Layers per Slice

| # | Layer | Project | Typical artefacts |
|---|-------|---------|-------------------|
| 1 | Domain | `MAS_BlazorWebApp.Domain` | Entity/aggregate, value objects, domain exceptions, invariants |
| 2 | Application | `MAS_BlazorWebApp.Application` | `I{Aggregate}Service` + implementation, DTOs, `I{Aggregate}Repository`, validation |
| 3 | Infrastructure | `MAS_BlazorWebApp.Infrastructure` | `IEntityTypeConfiguration<T>`, repository, `DbSet` in `AppDbContext`, SQLite migration |
| 4 | UI | `MAS_BlazorWebApp` | Page in `Components/Pages`, components, `@rendermode InteractiveServer`, `EditForm` |
| 5 | Tests | `MAS_BlazorWebApp.{Layer}.Tests` | MSTest: Domain invariants, Application with fakes, Infrastructure with SQLite in-memory, optional bUnit |

Not used: API/controller layer, HttpClient between UI and backend, MediatR/CQRS (unless the plan explicitly decides otherwise).

## Slice Template (in `docs/_work/plan.md`)

```markdown
### - [ ] S01-place-order
- Use cases: UC-01 | Edge cases: EC-01, EC-02
- Depends on: —
- Size: 9 files, 2 tests
- Security-sensitive: yes/no (auth, personal data, raw SQL, file upload)
- Review batch: R1
- Domain: Order, Quantity (VO), OrderEmptyException → `MAS_BlazorWebApp.Domain/Order/Order.cs`, `Quantity.cs`, `OrderEmptyException.cs`
- Application: IOrderService.PlaceOrderAsync, PlaceOrderDto, IOrderRepository → `MAS_BlazorWebApp.Application/Order/IOrderService.cs`, `OrderService.cs`, `IOrderRepository.cs`
- Infrastructure: OrderConfiguration, OrderRepository, migration AddOrders → `MAS_BlazorWebApp.Infrastructure/Order/OrderConfiguration.cs`, `OrderRepository.cs` (+ change `AppDbContext.cs`)
- UI: `MAS_BlazorWebApp/Components/Pages/PlaceOrder.razor`
- Tests: Order_UC01_PlaceOrder_WithValidItems_ReturnsOrderId, Order_EC01_PlaceOrder_WithoutItems_Throws
```

## Ordering Rules
1. The first slice creates missing layer projects and DI extensions (`AddApplication()`, `AddInfrastructure()`).
2. Slices introducing aggregates precede slices that consume them.
3. Cross-cutting concerns (authentication, layout) form their own slice.

## Review Batches
- The code review runs once per batch, not per slice (it uses an expensive cloud model); the security review runs once over all slices at the end.
- Max. 3 consecutive slices per batch, same aggregate preferred.
- `plan.md` lists them in `## Review Batches`; every slice file header names its batch.

## Size Limits (mandatory)
- Per slice: max. 1 aggregate root, max. 2 service methods, max. 1 page + 1 component, max. 5 tests, max. 10 new or changed files
- Per layer step: max. 4 new or changed files (shared files like `AppDbContext.cs` or `Program.cs` count)
- Anything larger: split the slice — never raise the limits
