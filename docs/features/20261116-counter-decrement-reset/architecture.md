---
type: architecture
plan_id: 20261116-counter-decrement-reset
feature: Counter Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-25
tags: [feature, blazor]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# Architecture — Counter Decrement & Reset

## Decision D1: no Clean Architecture layers for this feature

`requirements.md` Technical Constraints / `plan.md` Tech Stack fix decision **D1**: no
`Domain` / `Application` / `Infrastructure` projects are created and no ORM or persistence is
introduced. All Increment / Decrement / Reset behaviour lives in the `Counter.razor` `@code` block,
and Count is held in component state only. The repo's target Clean Architecture layout therefore does
not apply to this feature — see [decisions.md](./decisions.md).

## Key Components

No Domain entities, value objects, or enums exist for this feature (D1), so the table below lists the
component-level artefacts that carry the behaviour, sourced from `plan.md` slices S00–S03.

| Component | File | Note |
|-----------|------|------|
| Counter (page/component) | [`BlazorMAS/Components/Pages/Counter.razor`](../../../BlazorMAS/Components/Pages/Counter.razor) | `@page "/counter"`, Interactive Server. Holds `currentCount`; Increment/Decrement/Reset handlers with `disabled` bindings and code guards; `InitialCount` test hook clamped via `Math.Max` in `OnInitialized`. |
| Increment tests | [`BlazorMAS.Tests/Components/Pages/CounterIncrementTests.cs`](../../../BlazorMAS.Tests/Components/Pages/CounterIncrementTests.cs) | `Counter_UC01_...`, `Counter_EC01a_...`, `Counter_EC01b_...` |
| Decrement tests | [`BlazorMAS.Tests/Components/Pages/CounterDecrementTests.cs`](../../../BlazorMAS.Tests/Components/Pages/CounterDecrementTests.cs) | `Counter_UC02_...`, `Counter_EC02a_...`, `Counter_EC02b_...` |
| Reset tests | [`BlazorMAS.Tests/Components/Pages/CounterResetTests.cs`](../../../BlazorMAS.Tests/Components/Pages/CounterResetTests.cs) | `Counter_UC03_...`, `Counter_EC03a_...`, `Counter_EC03b_...` |
| Test project | [`BlazorMAS.Tests/BlazorMAS.Tests.csproj`](../../../BlazorMAS.Tests/BlazorMAS.Tests.csproj) | MSTest 4.0.2 + bUnit 2.15.2, net10.0, project reference to `BlazorMAS` (slice S00). |

## Component Interaction

Only the interactions that exist in `plan.md`/source — a single Blazor component plus its bUnit tests:

```mermaid
graph LR
    U[Anonymous User] -->|click Click me / Decrement / Reset| C[Counter.razor<br/>/counter, Interactive Server]
    C -->|Increment / Decrement / Reset| S[currentCount<br/>component state, 0..int.MaxValue]
    S -->|render| P["p role=status: Current count: N"]
    S -->|disabled bindings| B[button enable/disable state]
```

## Dependency Direction

```mermaid
graph TD
    T[BlazorMAS.Tests] -->|project reference| UI[BlazorMAS UI project]
    T --> BU[bUnit 2.15.2]
    T --> MT[MSTest 4.0.2]
    UI --> BX[Microsoft.AspNetCore.App framework reference]
    D1[Domain / Application / Infrastructure] -.->|deliberately absent — D1| UI
```

There is no `UI → Application → Domain` chain for this feature and no `Infrastructure` implementing
Application interfaces, because D1 keeps the logic in the UI component. The usual rule (inner layers
never reference outer layers) is unaffected: no inner layer was introduced.

## State Lifetime

Count is component state only — no database, no cache, no session store. Page reload, navigation, or a
circuit reconnect resets Count to 0. `InitialCount` is applied once in `OnInitialized` (never in
`OnParametersSet`) so a parent re-render cannot overwrite Count; negative values are clamped to 0
(EC-01b).
