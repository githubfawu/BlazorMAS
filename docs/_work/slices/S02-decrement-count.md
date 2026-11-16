# S02-decrement-count — UC-02 Decrement
plan_id: 20261116-counter-decrement-reset | wave: 3 | review batch: R2 | depends on: S01-increment-count | security-sensitive: no
context: UC-02 | EC-02a, EC-02b | Counter, Count, Decrement, Increment | tests: UC-02, EC-02a, EC-02b
skeleton: 270 chars | critical: 0 chars | TODOs: 2

<!-- context:begin — copied verbatim from docs/_work/requirements.md; do not edit by hand -->
### UC-02: DecrementCount
- **Actor:** Anonymous User
- **Precondition:** Counter page is open; Count > 0
- **Steps:**
  1. User clicks the "Decrement" button
  2. Count decreases by 1
- **Success:** Displayed Count is previous value − 1 and never below 0

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-02a | UC-02 | Count == 0 | "Decrement" button is disabled; Count cannot become negative |
| EC-02b | UC-02 | Decrement brings Count to 0 | "Decrement" button becomes disabled immediately |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Counter | The Counter page/component holding the current count in its own state | n/a (Blazor component) |
| Count | Current integer value shown as "Current count: N"; always in [0, int.MaxValue] | n/a (component state `currentCount`) |
| Decrement | Operation that lowers Count by 1; not possible at 0 | n/a (component method) |
| Increment | Operation that raises Count by 1 (existing "Click me" button) | n/a (component method) |

### Tests
- HAPPY PATH → `Counter_UC02_Decrement_FromTwo_ShowsOne`
- EC-02a → `Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled`
- EC-02b → `Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled`
<!-- context:end -->

## Decisions
1. New button "Decrement", class `btn btn-secondary`, native `<button>`, no extra aria attributes.
2. Position in the row: directly after "Click me" (order "Click me" | "Decrement" | "Reset").
3. `DecrementCount()` also guards in code (no decrement at 0) in addition to `disabled`, same pattern as `IncrementCount` (S01 decision 3).
4. Buttons stay inline siblings below the Count line (no wrapper element) so they render in one row.
5. Tests reach Count = 2 by clicking "Click me" twice — not via `InitialCount`.
6. Tests locate the button by CSS class (`button.btn-secondary`); same bUnit 2 pattern as S01.

## Files per Layer
- domain / application / infrastructure: n/a (requirements D1) | migration: none
- ui: `BlazorMAS/Components/Pages/Counter.razor` (change: "Decrement" button, `DecrementCount`)
- tests: `BlazorMAS.Tests/Components/Pages/CounterDecrementTests.cs` (new)

## Reference
- ui: `BlazorMAS/Components/Pages/Counter.razor` (`IncrementCount` + `disabled` from S01) | tests: `BlazorMAS.Tests/Components/Pages/CounterIncrementTests.cs`

## Uses
- S01: `BlazorMAS/Components/Pages/Counter.razor` (Counter, `IncrementCount`, `InitialCount`)
- S00: `BlazorMAS.Tests/BlazorMAS.Tests.csproj`

## Skeleton (contracts only)
### `BlazorMAS/Components/Pages/Counter.razor` (ui)
```razor
@* TODO: EC-02a, EC-02b; decision 2 *@
<button class="btn btn-secondary" @onclick="DecrementCount">Decrement</button>

@code {
    private void DecrementCount() => throw new NotImplementedException(); // TODO: UC-02, EC-02a; decision 3
}
```

## Critical code
none
