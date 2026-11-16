# S03-reset-count — UC-03 Reset
plan_id: 20261116-counter-decrement-reset | wave: 4 | review batch: R2 | depends on: S02-decrement-count | security-sensitive: no
context: UC-03 | EC-03a, EC-03b | Counter, Count, Reset, Increment, Decrement | tests: UC-03, EC-03a, EC-03b
skeleton: 270 chars | critical: 0 chars | TODOs: 2

<!-- context:begin — copied verbatim from docs/_work/requirements.md; do not edit by hand -->
### UC-03: ResetCount
- **Actor:** Anonymous User
- **Precondition:** Counter page is open; Count > 0
- **Steps:**
  1. User clicks the "Reset" button
  2. Count is set to 0 (no confirmation dialog)
- **Success:** Displayed Count is 0

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-03a | UC-03 | Count == 0 | "Reset" button is disabled |
| EC-03b | UC-03 | Reset performed | Count is 0; "Decrement" and "Reset" buttons are disabled |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Counter | The Counter page/component holding the current count in its own state | n/a (Blazor component) |
| Count | Current integer value shown as "Current count: N"; always in [0, int.MaxValue] | n/a (component state `currentCount`) |
| Reset | Operation that sets Count back to 0 | n/a (component method) |
| Increment | Operation that raises Count by 1 (existing "Click me" button) | n/a (component method) |
| Decrement | Operation that lowers Count by 1; not possible at 0 | n/a (component method) |

### Tests
- HAPPY PATH → `Counter_UC03_Reset_FromFive_ShowsZero`
- EC-03a → `Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled`
- EC-03b → `Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled`
<!-- context:end -->

## Decisions
1. New button "Reset", class `btn btn-outline-danger`, native `<button>`, no confirmation dialog, no extra aria attributes.
2. Position in the row: last, after "Decrement" (order "Click me" | "Decrement" | "Reset").
3. Reset sets Count to 0 directly (not via repeated Decrement).
4. Buttons stay inline siblings below the Count line (no wrapper element), as in S02.
5. Tests reach Count = 5 by clicking "Click me" five times — not via `InitialCount`.
6. Tests locate buttons by CSS class (`button.btn-outline-danger`, `button.btn-secondary`); same bUnit 2 pattern as S01.

## Files per Layer
- domain / application / infrastructure: n/a (requirements D1) | migration: none
- ui: `BlazorMAS/Components/Pages/Counter.razor` (change: "Reset" button, `ResetCount`)
- tests: `BlazorMAS.Tests/Components/Pages/CounterResetTests.cs` (new)

## Reference
- ui: `BlazorMAS/Components/Pages/Counter.razor` (`DecrementCount` + `disabled` from S02) | tests: `BlazorMAS.Tests/Components/Pages/CounterDecrementTests.cs`

## Uses
- S02: `BlazorMAS/Components/Pages/Counter.razor` (Counter, `DecrementCount`, "Decrement" button)
- S00: `BlazorMAS.Tests/BlazorMAS.Tests.csproj`

## Skeleton (contracts only)
### `BlazorMAS/Components/Pages/Counter.razor` (ui)
```razor
@* TODO: EC-03a, EC-03b; decision 2 *@
<button class="btn btn-outline-danger" @onclick="ResetCount">Reset</button>

@code {
    private void ResetCount() => throw new NotImplementedException(); // TODO: UC-03, EC-03b; decision 3
}
```

## Critical code
none
