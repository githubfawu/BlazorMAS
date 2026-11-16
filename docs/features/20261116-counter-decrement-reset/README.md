---
type: feature-readme
plan_id: 20261116-counter-decrement-reset
feature: Counter Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor]
related: [architecture.md, decisions.md, requirements.md, plan.md]
---

# Counter Decrement & Reset

On the Counter page (`/counter`, Interactive Server) the user can lower the Count (Decrement) and set it back to 0 (Reset), in addition to the existing Increment. Count lives only in component state; reload or navigation resets it to 0.

See [Architecture](./architecture.md), [Decisions](./decisions.md), [Requirements](./requirements.md), [Plan](./plan.md).

## Use Cases

| ID | Use Case | Slice | Behavior |
|----|----------|-------|----------|
| UC-01 | IncrementCount | S01-increment-count | "Click me" raises Count by 1; disabled at `int.MaxValue` (EC-01a); negative `InitialCount` starts at 0 (EC-01b) |
| UC-02 | DecrementCount | S02-decrement-count | "Decrement" lowers Count by 1; disabled at 0 (EC-02a, EC-02b) |
| UC-03 | ResetCount | S03-reset-count | "Reset" sets Count to 0 without confirmation; disabled at 0 (EC-03a, EC-03b) |

Supporting slice: S00-setup (test project `BlazorMAS.Tests`, MSTest + bUnit, entry in `BlazorMAS.slnx`).

UI: buttons in one row "Click me" | "Decrement" | "Reset" (`btn-primary`, `btn-secondary`, `btn-outline-danger`).

## Test Results

| Total | Passed | Failed | Skipped |
|-------|--------|--------|---------|
| 9 | 9 | 0 | 0 |

Source: `dotnet test BlazorMAS.slnx` (project `BlazorMAS.Tests`). Full build: 0 errors, 0 warnings.

## Open Points

Accepted or skipped at review gates (verbatim):

- R2-01 | 🟠 HIGH | S02 tests | CounterDecrementTests.cs:25-33 | EC-02a test only checks the disabled attribute; the in-code guard against negative Count is not exercised (accepted at gate).
- R1-01 | 🟡 | S01 tests | CounterIncrementTests.cs:22 | EC-01a overflow guard in IncrementCount not exercised by a test.
- R1-02 | 🟢 | S00 tests | BlazorMAS.Tests.csproj:1 | Uses Microsoft.NET.Sdk + MSTest package instead of MSTest.Sdk (plan deviation; builds fine).
- R2-02 | 🟢 | S03 ui | Counter.razor:11-12 | currentCount == 0 condition duplicated on Decrement and Reset buttons.
- S01 | 🟡 security | S01 ui | Counter.razor:15 | InitialCount test hook on production page; add comment forbidding query/route binding.
- S02 | 🟡 security | S00 tests | BlazorMAS.Tests.csproj:11-12 | No vulnerability audit of bunit/MSTest (run dotnet list package --vulnerable --include-transitive).

## Out of Scope

Persistence, configurable step/start/maximum, new Domain/Application/Infrastructure projects, keyboard shortcuts, localization, authentication, Reset confirmation, shared counter.
