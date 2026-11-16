# Feature Documentation: 20261116-counter-decrement-reset

**Feature Name:** Counter Decrement & Reset
**Plan ID:** 20261116-counter-decrement-reset
**Date:** 2026-11-16

## Overview

This feature extends the existing `Counter.razor` component in the `BlazorMAS` project to include decrement and reset functionalities. The feature is implemented as a vertical slice, adhering to the Clean Architecture principles and the DDD (Domain-Driven Design) ubiquitous language defined in the requirements.

## Key Domain Entities

| Entity | Description | File | Note |
|-------|-------------|------|-----|
| Counter | The Counter page/component holding the current count in its own state | `BlazorMAS/Components/Pages/Counter.razor` | n/a (Blazor component) |
| Count | Current integer value shown as "Current count: N"; always in [0, int.MaxValue] | `BlazorMAS/Components/Pages/Counter.razor` | n/a (component state `currentCount`) |
| Increment | Operation that raises Count by 1 (existing "Click me" button) | `BlazorMAS/Components/Pages/Counter.razor` | n/a (component method) |
| Decrement | Operation that lowers Count by 1; not possible at 0 | `BlazorMAS/Components/Pages/Counter.razor` | n/a (component method) |
| Reset | Operation that sets Count back to 0 | `BlazorMAS/Components/Pages/Counter.razor` | n/a (component method) |
| InitialCount | public [Parameter] test hook that sets the starting Count once on first parameter set | `BlazorMAS/Components/Pages/Counter.razor` | n/a (Blazor component parameter) |

## Use Cases

### UC-01: IncrementCount
- **Actor:** Anonymous User
- **Precondition:** Counter page is open; Count < int.MaxValue
- **Steps:**
  1. User clicks the "Click me" button
  2. Count increases by 1
- **Success:** Displayed Count is previous value + 1

### UC-02: DecrementCount
- **Actor:** Anonymous User
- **Precondition:** Counter page is open; Count > 0
- **Steps:**
  1. User clicks the "Decrement" button
  2. Count decreases by 1
- **Success:** Displayed Count is previous value − 1 and never below 0

### UC-03: ResetCount
- **Actor:** Anonymous User
- **Precondition:** Counter page is open; Count > 0
- **Steps:**
  1. User clicks the "Reset" button
  2. Count is set to 0 (no confirmation dialog)
- **Success:** Displayed Count is 0

## Edge Cases

| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01a | UC-01 | Count == int.MaxValue | "Click me" (Increment) button is disabled; no overflow |
| EC-01b | UC-01 | InitialCount < 0 | Count starts at 0 |
| EC-02a | UC-02 | Count == 0 | "Decrement" button is disabled; Count cannot become negative |
| EC-02b | UC-02 | Decrement brings Count to 0 | "Decrement" button becomes disabled immediately |
| EC-03a | UC-03 | Count == 0 | "Reset" button is disabled |
| EC-03b | UC-03 | Reset performed | Count is 0; "Decrement" and "Reset" buttons are disabled |

## Architecture

The feature is implemented as a vertical slice, adhering to the Clean Architecture principles. The logic is contained within the `Counter.razor` component, and no additional projects (Domain, Application, Infrastructure) are created.

### Component Diagram

```mermaid
componentDiagram
    direction LR
    Counter["Counter.razor"]
    Counter --> Increment : IncrementCount()
    Counter --> Decrement : DecrementCount()
    Counter --> Reset : ResetCount()
```

### Dependency Rules

- The `Counter.razor` component is the only component in the UI layer.
- The component contains all the logic for incrementing, decrementing, and resetting the count.
- No external dependencies are introduced.

## Test Results

| Metric | Value |
|--------|-------|
| Total Tests | 9 |
| Passed Tests | 9 |
| Failed Tests | 0 |
| Skipped Tests | 0 |

## Open Points

The following issues were identified but not addressed:

- **R1-01:** EC-01a test does not assert Count stays int.MaxValue (CounterIncrementTests.cs:27-34)
- **R1-02:** test csproj uses Microsoft.NET.Sdk + MSTest package instead of MSTest.Sdk
- **R1-03:** block-scoped namespace/redundant using in CounterIncrementTests.cs
- **R1-04:** redundant `= 0` initializer in Counter.razor:16
- **R2-01:** block-scoped namespace in CounterDecrementTests/CounterResetTests
- **R2-02:** test classes not sealed
- **R2-03:** EC-03b test does not assert "Current count: 0" (CounterResetTests.cs:61-62)
- **R2-04:** DecrementCount/ResetCount are void not async Task (consistent with IncrementCount)
- **S01:** comment that /counter is public by design
- **S02:** comment that InitialCount is a test hook, not to be bound to query/route

## Decisions

### D1: No Domain/Application/Infrastructure Projects

The feature is implemented as a vertical slice, adhering to the Clean Architecture principles. The logic is contained within the `Counter.razor` component, and no additional projects (Domain, Application, Infrastructure) are created.

## Security

No security-sensitive use cases were identified. The feature does not introduce any authentication, authorization, or data persistence requirements. The Count lives in the component state only and is reset to 0 on page reload or navigation.

## Conclusion

The feature has been successfully implemented and tested. All tests pass, and the feature is ready for deployment.

## References

- [Requirements](requirements.md)
- [Plan](plan.md)
- [Architecture](architecture.md)
- [Decisions](decisions.md)
