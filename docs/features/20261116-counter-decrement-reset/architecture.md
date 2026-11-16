---
type: architecture
plan_id: 20261116-counter-decrement-reset
feature: Counter: Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor]
related: [README.md, decisions.md, requirements.md, plan.md]
---
# Architecture — Counter: Decrement & Reset

Per decision D1 (see [Decisions](./decisions.md) and decision D1 in
[Requirements](./requirements.md)), this feature introduces **no** Domain, Application, or
Infrastructure projects. There is no Clean Architecture layering to show for this feature: all
behaviour lives in the `Counter` component's `@code` block, and the only other artefacts are
bUnit component tests. The diagrams below reflect exactly what exists in
[Plan](./plan.md) — no invented layers.

## Key Domain Entities

There are no Domain entities, value objects, or enums for this feature (no Domain project exists).
The glossary terms from [Requirements](./requirements.md) are component state and operations, not
DDD types:

| Term | File | Note |
|------|------|------|
| Counter / Count / Increment / Decrement / Reset / InitialCount | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | n/a (Blazor component): Count is component state `currentCount`; Increment/Decrement/Reset are component methods; InitialCount is a public `[Parameter]` test hook (negative → clamped to 0) |

## Component structure

```mermaid
flowchart TD
    subgraph BlazorMAS["BlazorMAS (Blazor Web App, Interactive Server)"]
        CR["Counter.razor (@page \"/counter\")"]
        CR --- P["InitialCount [Parameter] test hook<br/>(applied once in OnInitialized, negative → 0)"]
        CR --- S["currentCount (component state, [0, int.MaxValue])"]
        CR --- B1["\"Click me\" btn-primary<br/>disabled at int.MaxValue"]
        CR --- B2["\"Decrement\" btn-secondary<br/>disabled at 0"]
        CR --- B3["\"Reset\" btn-outline-danger<br/>disabled at 0"]
    end
    U["Anonymous User"] -->|click| B1
    U -->|click| B2
    U -->|click| B3
    B1 -->|IncrementCount, guarded| S
    B2 -->|DecrementCount, guarded| S
    B3 -->|ResetCount → 0| S
    P -->|first parameter set| S
```

No database, no external services, no DI-registered services are involved — Count lives in
component state only and is reset to 0 on reload or navigation.

## Test dependencies

```mermaid
flowchart LR
    T1["CounterIncrementTests.cs"] --> BU["bUnit + MSTest<br/>(BlazorMAS.Tests)"]
    T2["CounterDecrementTests.cs"] --> BU
    T3["CounterResetTests.cs"] --> BU
    BU -->|render / click| CR["Counter.razor"]
```

- Tests reach start values by clicking "Click me" (UC-02/UC-03), except EC-01a/EC-01b which use the
  `InitialCount` hook ([Plan](./plan.md), Resolved Decisions).
- Test names are derived 1:1 from UC/EC IDs (`Counter_UCnn_...` / `Counter_ECnnx_...`) per
  [Requirements](./requirements.md).

## Files touched by this feature

From [Plan](./plan.md) (exact paths listed there; no other files changed):

| Artefact | File |
|----------|------|
| Counter component (S01–S03) | `BlazorMAS/Components/Pages/Counter.razor` (change) |
| Test project setup (S00) | `BlazorMAS.Tests/BlazorMAS.Tests.csproj`, `BlazorMAS.Tests/MSTestSettings.cs` (new), `BlazorMAS.slnx` (change) |
| Increment tests (S01) | `BlazorMAS.Tests/Components/Pages/CounterIncrementTests.cs` (new) |
| Decrement tests (S02) | `BlazorMAS.Tests/Components/Pages/CounterDecrementTests.cs` (new) |
| Reset tests (S03) | `BlazorMAS.Tests/Components/Pages/CounterResetTests.cs` (new) |
