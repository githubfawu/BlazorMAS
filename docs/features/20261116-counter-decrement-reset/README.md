---
type: feature-readme
plan_id: 20261116-counter-decrement-reset
feature: Counter: Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor]
related: [architecture.md, decisions.md, requirements.md, plan.md]
---
# Counter: Decrement & Reset

On the Counter page (`/counter`, Interactive Server), an Anonymous User can now lower the Count
back down and set it to 0, in addition to the existing Increment. All behaviour lives in the
`Counter` component itself — per decision D1 no Domain/Application/Infrastructure projects were
introduced ([Decisions](./decisions.md)).

Terms below use the DDD glossary from [Requirements](./requirements.md): **Counter**, **Count**,
**Increment**, **Decrement**, **Reset**, **InitialCount**.

## What the Counter does

- **Count** is an integer always in `[0, int.MaxValue]`, held in component state only — page reload
  or navigation resets it to 0 (no persistence, out of scope).
- **Increment** (existing "Click me" button): raises Count by 1; at `int.MaxValue` the button is
  disabled and the operation is guarded (EC-01a, no overflow).
- **Decrement** (new "Decrement" button): lowers Count by 1; at 0 the button is disabled and the
  operation is guarded, so Count never goes negative (EC-02a, EC-02b).
- **Reset** (new "Reset" button): sets Count to 0 directly, no confirmation dialog; at 0 the button
  is disabled (EC-03a, EC-03b).
- **InitialCount**: public `[Parameter]` test hook that sets the starting Count once on first
  parameter set; negative values are clamped to 0 (EC-01b). No UI exposes it.

## UI

- Three native `<button>` elements in one row below the Count line, order
  "Click me" | "Decrement" | "Reset".
- Bootstrap styles: "Click me" `btn btn-primary` (unchanged), "Decrement" `btn btn-secondary`,
  "Reset" `btn btn-outline-danger`.
- Existing `role="status"` on the Count paragraph unchanged; no extra ARIA or keyboard shortcuts.

## Implementation slices (all complete)

| Slice | Scope | Review batch |
|-------|-------|--------------|
| S00-setup | Test project `BlazorMAS.Tests` (MSTest + bUnit) | R1 |
| S01-increment-count | UC-01 + EC-01a/EC-01b: `InitialCount` hook, upper-bound guard | R1 |
| S02-decrement-count | UC-02 + EC-02a/EC-02b: "Decrement" button | R2 |
| S03-reset-count | UC-03 + EC-03a/EC-03b: "Reset" button | R2 |

See [Plan](./plan.md) for exact file paths per slice and [Architecture](./architecture.md) for the
component layout.

## Test Results

Source: `docs/_work/reports/full-unit-tester.md` (Phase 5 full run, `dotnet test
BlazorMAS.Tests/BlazorMAS.Tests.csproj`). Full build: 0 errors / 0 warnings.

| Total | Passed | Failed | Skipped |
|-------|--------|--------|---------|
| 9 | 9 | 0 | 0 |

Coverage — every UC/EC from the requirements has a matching passing test:

| ID | Test | Result |
|----|------|--------|
| UC-01 | `Counter_UC01_Increment_FromZero_ShowsOne` | passed |
| EC-01a | `Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled` | passed |
| EC-01b | `Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero` | passed |
| UC-02 | `Counter_UC02_Decrement_FromTwo_ShowsOne` | passed |
| EC-02a | `Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled` | passed |
| EC-02b | `Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled` | passed |
| UC-03 | `Counter_UC03_Reset_FromFive_ShowsZero` | passed |
| EC-03a | `Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled` | passed |
| EC-03b | `Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled` | passed |

## Open Points

Skipped by the user at the deferred-issues gate (all 10, verbatim):

- R1-01 | medium | S01 tests | CounterIncrementTests.cs:31-42 | EC-01a test never clicks, so the code guard in IncrementCount is untested
- R1-02 | medium | S01 tests | CounterIncrementTests.cs:19-50 | selector strings repeated as magic strings
- R1-03 | low | S01 ui/tests | Counter.razor:13-32, CounterIncrementTests.cs:6-10 | comments reference 'decision N'/'slice S01' from gitignored docs/_work
- R1-04 | low | S00 tests | BlazorMAS.Tests.csproj:1 | Microsoft.NET.Sdk + MSTest package used instead of MSTest.Sdk from the skeleton
- R2-01 | medium | S02 tests | CounterDecrementTests.cs:45 | EC-02a test only checks the start value, the guard in DecrementCount is untested
- R2-02 | low | S03 tests | CounterResetTests.cs:47 | misleading comment 'Count stays at 0'
- R2-03 | low | S02/S03 ui | Counter.razor:11-16 | multi-line markup comments restate slice decisions
- R2-04 | low | S03 ui | Counter.razor:57 | comment in ResetCount describes markup, not the method
- S01 | suggestion | S01 ui | Counter.razor:24-25 | add comment that public InitialCount must never be bound to query string/route
- S02 | suggestion | S00 tests | BlazorMAS.Tests.csproj:11-12 | package references not checked for vulnerabilities (run dotnet list package --vulnerable --include-transitive)

## Related

- [Architecture](./architecture.md) · [Decisions](./decisions.md)
- [Requirements (archived)](./requirements.md) · [Plan (archived)](./plan.md)
