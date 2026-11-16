---
type: architecture
plan_id: 20261116-counter-decrement-reset
feature: Counter Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor, counter]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# Architecture — Counter Decrement & Reset

No Domain, Application, or Infrastructure layers exist for this feature (requirements D1).
All logic lives in the Counter component's `@code` block; Count is component state with no
persistence. The test project references the UI project directly.

## Key Domain Entities

No domain types exist (the DDD glossary marks every term "n/a"). The table lists the
component-level terms from the DDD glossary and their source files:

| Term | File | Note |
|------|------|------|
| Counter | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | Counter page/component holding the current count in its own state |
| Count | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | Component state `currentCount`; always in [0, int.MaxValue] |
| Increment | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | `IncrementCount()`; raises Count by 1, guarded at int.MaxValue |
| Decrement | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | `DecrementCount()`; lowers Count by 1, guarded at 0 |
| Reset | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | `ResetCount()`; sets Count to 0 |
| InitialCount | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | Public `[Parameter]` test hook; negative values clamped to 0 (EC-01b) |

## Components

```mermaid
graph LR
    subgraph BlazorMAS ["BlazorMAS (UI)"]
        Counter["Counter.razor<br/>/counter · Interactive Server<br/>Increment · Decrement · Reset"]
    end
    subgraph BlazorMAS_Tests ["BlazorMAS.Tests (MSTest + bUnit 2)"]
        T1["CounterIncrementTests.cs"]
        T2["CounterDecrementTests.cs"]
        T3["CounterResetTests.cs"]
    end
    T1 --> Counter
    T2 --> Counter
    T3 --> Counter
```

## Dependency Rules

- `BlazorMAS.Tests` → `BlazorMAS` (project reference; bUnit 2 renders the Counter component).
- No Domain/Application/Infrastructure projects (D1); no `DbContext`, no repositories, no
  Application services.
- Count is component state only — page reload or navigation resets it to 0.
