---
tags: [feature, blazor]
---

# Counter: Decrement & Reset

## Overview

This feature extends the Counter component to allow users to decrement and reset the count value. It builds upon the existing increment functionality by adding two new buttons: "Decrement" and "Reset".

## Domain Entities

| Entity | File | Note |
|--------|------|------|
| Counter | `BlazorMAS/Components/Pages/Counter.razor` | Component with `currentCount` state |

## Use Cases

- **UC-01: IncrementCount** - Increases the count by 1
- **UC-02: DecrementCount** - Decreases the count by 1 (disabled when count is 0)
- **UC-03: ResetCount** - Sets the count back to 0 (disabled when count is 0)

## Edge Cases

- **EC-01a**: When count reaches `int.MaxValue`, the increment button is disabled
- **EC-01b**: When `InitialCount` is negative, count starts at 0
- **EC-02a**: When count is 0, the decrement button is disabled
- **EC-02b**: When decrement brings count to 0, the decrement button becomes disabled
- **EC-03a**: When count is 0, the reset button is disabled
- **EC-03b**: After reset, both decrement and reset buttons are disabled

## Test Results

| Total | Passed | Failed | Skipped |
|-------|--------|--------|---------|
| 9 | 9 | 0 | 0 |

## Architecture

![Architecture Diagram](./architecture.md)

## Decisions

See [decisions.md](./decisions.md)

## Obstacles

None

## Runbook

None