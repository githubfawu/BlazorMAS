---
type: feature-readme
plan_id: 20261116-counter-decrement-reset
feature: Counter: Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor, counter]
related: [architecture.md, decisions.md, requirements.md, plan.md]
---

# Counter: Decrement & Reset

## Overview

Extends the Counter page (`/counter`, Interactive Server) so the user can lower the Count with a
Decrement operation and set it back to 0 with a Reset operation, alongside the existing Increment
("Click me"). All logic stays in `Counter.razor` `@code` — no Domain/Application/Infrastructure
projects (decision D1). Count is component state only: page reload or navigation resets it to 0.

## Use Cases

| ID | Name | Summary |
|----|------|---------|
| UC-01 | IncrementCount | Raises Count by 1; button disabled at int.MaxValue (EC-01a); negative InitialCount clamped to 0 (EC-01b) |
| UC-02 | DecrementCount | Lowers Count by 1; button disabled at 0 (EC-02a, EC-02b) |
| UC-03 | ResetCount | Sets Count to 0 without confirmation; button disabled at 0 (EC-03a, EC-03b) |

## Edge Cases

| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01a | UC-01 | Count == int.MaxValue | "Click me" (Increment) button is disabled; no overflow |
| EC-01b | UC-01 | InitialCount < 0 | Count starts at 0 |
| EC-02a | UC-02 | Count == 0 | "Decrement" button is disabled; Count cannot become negative |
| EC-02b | UC-02 | Decrement brings Count to 0 | "Decrement" button becomes disabled immediately |
| EC-03a | UC-03 | Count == 0 | "Reset" button is disabled |
| EC-03b | UC-03 | Reset performed | Count is 0; "Decrement" and "Reset" buttons are disabled |

## UI

Buttons in one row below the Count line, in order: "Click me" (`btn btn-primary`) | "Decrement"
(`btn btn-secondary`) | "Reset" (`btn btn-outline-danger`). Native `<button>` elements with visible
text only; `role="status"` on the Count paragraph unchanged. Step size fixed at 1; Count starts at 0.

## Test Results

| Total | Passed | Failed | Skipped |
|-------|--------|--------|---------|
| 9 | 9 | 0 | 0 |

Source: `docs/_work/reports/full-unit-tester.md` (2026-11-16, `dotnet test BlazorMAS.slnx`).

## Open Points

Skipped deferred review issues (gate: "skip"):

- R1-01 (medium, tests, CounterIncrementTests.cs:30-43: EC-01a test never triggers an increment at int.MaxValue, in-code guard untested)
- R1-02 (low, Counter.razor:13: comments refer to gitignored slice decision numbers)
- R1-03 (low, BlazorMAS.Tests.csproj:1: Microsoft.NET.Sdk + MSTest package instead of MSTest.Sdk)
- R2-01 (low, Counter.razor:12: duplicated `currentCount == 0` disabled expression)
- R2-02 (low, test CountPrefix duplicated)
- R2-03 (low, CounterResetTests.cs:20: literal 5 in loop and assertion)
- S01 (suggestion, Counter.razor:15: InitialCount on routable page must never be bound from route/query)

## Related

- [Architecture](./architecture.md)
- [Decisions](./decisions.md)
- [Requirements](./requirements.md)
- [Plan](./plan.md)
