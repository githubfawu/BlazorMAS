---
type: architecture
plan_id: 20261116-counter-decrement-reset
feature: Counter Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# Architecture — Counter Decrement & Reset

Per decision D1 in [Requirements](./requirements.md), no Domain, Application or Infrastructure project is introduced. Count, Increment, Decrement and Reset are state and methods of the UI component `Counter`; there is no persistence.

## Key Domain Entities

| Entity | File | Notes |
|--------|------|-------|
| — | — | None. `plan.md` lists no Domain/Application/Infrastructure files (D1). |

## Component Interaction

```mermaid
flowchart LR
    User -->|click| Inc["Click me"]
    User -->|click| Dec["Decrement"]
    User -->|click| Res["Reset"]
    Inc -->|IncrementCount| Count[("currentCount")]
    Dec -->|DecrementCount| Count
    Res -->|ResetCount| Count
    Count -->|"Current count: N"| View["Counter.razor"]
```

Disabled state: "Click me" at `int.MaxValue`; "Decrement" and "Reset" at 0.

## Files (from plan)

| Layer | File |
|-------|------|
| UI | `BlazorMAS/Components/Pages/Counter.razor` (changed in S01, S02, S03) |
| Tests | `BlazorMAS.Tests/BlazorMAS.Tests.csproj`, `BlazorMAS.Tests/MSTestSettings.cs`, `BlazorMAS.slnx` (S00) |
| Tests | `BlazorMAS.Tests/Components/Pages/CounterIncrementTests.cs`, `CounterDecrementTests.cs`, `CounterResetTests.cs` |

## Dependency Rule

`BlazorMAS.Tests` references the UI project `BlazorMAS`; no other layers exist for this feature.
