---
type: architecture
plan_id: 20261116-counter-decrement-reset
feature: Counter: Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor, counter]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# Counter: Decrement & Reset — Architecture

Per decision D1 (requirements), no Domain/Application/Infrastructure projects exist for this
feature: all logic lives in the `Counter` component's `@code` block, and `BlazorMAS.Tests` holds
bUnit component tests.

## Key Domain Entities

No domain entities — no Domain layer (D1). Component state and operations, per the DDD glossary:

| Term | File | Note |
|------|------|------|
| Counter | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | Counter page/component holding the current count in its own state |
| Count | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | `currentCount`; always in [0, int.MaxValue] |
| Increment | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | `IncrementCount`; "Click me" button; guard at int.MaxValue |
| Decrement | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | `DecrementCount`; "Decrement" button; guard at 0 |
| Reset | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | `ResetCount`; "Reset" button; sets Count to 0 |
| InitialCount | [Counter.razor](../../../BlazorMAS/Components/Pages/Counter.razor) | public `[Parameter]` test hook; negative clamped to 0 in `OnInitialized` |

## Components

```mermaid
flowchart LR
    subgraph BlazorMAS
        Counter["Counter page (/counter, Interactive Server)"]
        CountLine["Count line (role=status)"]
        Inc["Click me (btn-primary)"]
        Dec["Decrement (btn-secondary)"]
        Rst["Reset (btn-outline-danger)"]
    end
    subgraph BlazorMAS.Tests
        T1[CounterIncrementTests]
        T2[CounterDecrementTests]
        T3[CounterResetTests]
    end
    Counter --- CountLine
    Counter --- Inc
    Counter --- Dec
    Counter --- Rst
    T1 -. bUnit .-> Counter
    T2 -. bUnit .-> Counter
    T3 -. bUnit .-> Counter
```

## Operations

```mermaid
flowchart TD
    A[User clicks button] --> B{operation}
    B -->|Increment| C{Count < int.MaxValue?}
    C -->|yes| D[Count += 1]
    C -->|no| E[no change; button disabled]
    B -->|Decrement| F{Count > 0?}
    F -->|yes| G[Count -= 1]
    F -->|no| H[no change; button disabled]
    B -->|Reset| I[Count = 0]
    D --> J[disabled states re-evaluated]
    G --> J
    I --> J
```

## Dependency Rules

```mermaid
flowchart LR
    Tests[BlazorMAS.Tests] -->|ProjectReference| UI[BlazorMAS]
```

- `BlazorMAS.Tests` references `BlazorMAS` (bUnit renders `Counter` directly).
- No other project references; no persistence, no external services.
