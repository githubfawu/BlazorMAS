# S01-increment-count — UC-01 Increment
plan_id: 20261116-counter-decrement-reset | wave: 2 | review batch: R1 | depends on: S00-setup | security-sensitive: no
context: UC-01 | EC-01a, EC-01b | Counter, Count, Increment, InitialCount | tests: UC-01, EC-01a, EC-01b
skeleton: 440 chars | critical: 0 chars | TODOs: 3

<!-- context:begin — copied verbatim from docs/_work/requirements.md; do not edit by hand -->
### UC-01: IncrementCount (existing, behavior extended with upper-bound guard)
- **Actor:** Anonymous User
- **Precondition:** Counter page is open; Count < int.MaxValue
- **Steps:**
  1. User clicks the "Click me" button
  2. Count increases by 1
- **Success:** Displayed Count is previous value + 1

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01a | UC-01 | Count == int.MaxValue | "Click me" (Increment) button is disabled; no overflow |
| EC-01b | UC-01 | InitialCount < 0 | Count starts at 0 |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Counter | The Counter page/component holding the current count in its own state | n/a (Blazor component) |
| Count | Current integer value shown as "Current count: N"; always in [0, int.MaxValue] | n/a (component state `currentCount`) |
| Increment | Operation that raises Count by 1 (existing "Click me" button) | n/a (component method) |
| InitialCount | public [Parameter] test hook that sets the starting Count once on first parameter set | n/a (Blazor component parameter) |

### Tests
- HAPPY PATH → `Counter_UC01_Increment_FromZero_ShowsOne`
- EC-01a → `Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled`
- EC-01b → `Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero`
<!-- context:end -->

## Scope
Upper-bound guard for the existing Increment ("Click me") plus the `InitialCount` test hook so EC-01a can start at Count = int.MaxValue. The hook is not exposed by any UI (requirements Out of Scope).

## Decisions
1. Test hook: `[Parameter] public int InitialCount { get; set; }` on `Counter.razor` (public, name per glossary).
2. Apply `InitialCount` once in `OnInitialized` — never in `OnParametersSet` (a parent re-render would overwrite Count). Negative values are clamped to 0 (EC-01b).
3. `IncrementCount()` also guards in code (no increment at int.MaxValue) in addition to the `disabled` attribute — no overflow even if the event fires.
4. Existing markup stays: `role="status"` paragraph, text "Current count: N", "Click me" with `btn btn-primary`. Add only `disabled`.
5. Tests: class inherits bUnit 2 `BunitContext`; render with `Render<Counter>(...)` (not bUnit 1 `TestContext`/`RenderComponent`). EC-01a and EC-01b set the start value via `InitialCount` parameter.
6. Tests locate the button by CSS class (`button.btn-primary`) and read Count from `p[role=status]`.

## Files per Layer
- domain / application / infrastructure: n/a (requirements D1) | migration: none
- ui: `BlazorMAS/Components/Pages/Counter.razor` (change: `InitialCount` hook, `OnInitialized`, `disabled` on "Click me", guard in `IncrementCount`)
- tests: `BlazorMAS.Tests/Components/Pages/CounterIncrementTests.cs` (new — namespace `BlazorMAS.Tests.Components.Pages`)

## Reference
- ui: `BlazorMAS/Components/Pages/Counter.razor` (the file itself) | tests: none (first test file)

## Uses
- S00: `BlazorMAS.Tests/BlazorMAS.Tests.csproj` (project with bunit + reference to BlazorMAS)

## Skeleton (contracts only)
### `BlazorMAS/Components/Pages/Counter.razor` (ui)
```razor
@* TODO: EC-01a *@
<button class="btn btn-primary" @onclick="IncrementCount">Click me</button>

@code {
    [Parameter] public int InitialCount { get; set; } // test hook; decision 1

    private int currentCount = 0;

    protected override void OnInitialized() => throw new NotImplementedException(); // TODO: EC-01a, EC-01b; decision 2

    private void IncrementCount() => throw new NotImplementedException(); // TODO: UC-01, EC-01a; decision 3
}
```

## Critical code
none
