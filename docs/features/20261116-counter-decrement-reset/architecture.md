# Architecture Documentation: 20261116-counter-decrement-reset

**Feature Name:** Counter Decrement & Reset
**Plan ID:** 20261116-counter-decrement-reset
**Date:** 2026-11-16

## Overview

This document describes the architecture of the Counter Decrement & Reset feature. The feature is implemented as a vertical slice, adhering to the Clean Architecture principles and the DDD (Domain-Driven Design) ubiquitous language defined in the requirements.

## Key Domain Entities

| Entity | Description | File | Note |
|-------|-------------|------|-----|
| Counter | The Counter page/component holding the current count in its own state | `BlazorMAS/Components/Pages/Counter.razor` | n/a (Blazor component) |
| Count | Current integer value shown as "Current count: N"; always in [0, int.MaxValue] | `BlazorMAS/Components/Pages/Counter.razor` | n/a (component state `currentCount`) |
| Increment | Operation that raises Count by 1 (existing "Click me" button) | `BlazorMAS/Components/Pages/Counter.razor` | n/a (component method) |
| Decrement | Operation that lowers Count by 1; not possible at 0 | `BlazorMAS/Components/Pages/Counter.razor` | n/a (component method) |
| Reset | Operation that sets Count back to 0 | `BlazorMAS/Components/Pages/Counter.razor` | n/a (component method) |
| InitialCount | public [Parameter] test hook that sets the starting Count once on first parameter set | `BlazorMAS/Components/Pages/Counter.razor` | n/a (Blazor component parameter) |

## Architecture Diagram

```mermaid
componentDiagram
    direction LR
    Counter["Counter.razor"]
    Counter --> Increment : IncrementCount()
    Counter --> Decrement : DecrementCount()
    Counter --> Reset : ResetCount()
```

## Dependency Rules

- The `Counter.razor` component is the only component in the UI layer.
- The component contains all the logic for incrementing, decrementing, and resetting the count.
- No external dependencies are introduced.

## Component Details

### Counter.razor

The `Counter.razor` component is the main component for the Counter feature. It contains the following:

- **State:** `currentCount` (int)
- **Methods:**
  - `IncrementCount()`: Increases the count by 1
  - `DecrementCount()`: Decreases the count by 1
  - `ResetCount()`: Resets the count to 0
- **Parameters:**
  - `InitialCount` (int): A test hook that sets the starting Count once on first parameter set

### UI Components

The UI components are as follows:

- **Increment Button:** "Click me" (btn btn-primary)
- **Decrement Button:** "Decrement" (btn btn-secondary)
- **Reset Button:** "Reset" (btn btn-outline-danger)

### Test Components

The test components are as follows:

- **CounterIncrementTests.cs:** Tests for the IncrementCount functionality
- **CounterDecrementTests.cs:** Tests for the DecrementCount functionality
- **CounterResetTests.cs:** Tests for the ResetCount functionality

## Test Results

| Metric | Value |
|--------|-------|
| Total Tests | 9 |
| Passed Tests | 9 |
| Failed Tests | 0 |
| Skipped Tests | 0 |

## Conclusion

The feature has been successfully implemented and tested. All tests pass, and the feature is ready for deployment.

## References

- [Requirements](requirements.md)
- [Plan](plan.md)
- [Decisions](decisions.md)
