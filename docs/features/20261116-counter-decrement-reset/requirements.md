---
type: requirements
plan_id: 20261116-counter-decrement-reset
feature: Counter: Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor, counter]
related: [README.md, architecture.md, decisions.md, plan.md]
archived: true
archived_date: 2026-11-16
---

# Requirements — BlazorMAS Counter: Decrement & Reset
plan_id: 20261116-counter-decrement-reset
date: 2026-11-16

Initial requirement: "Auf der Counter-Seite soll man den Zähler auch wieder verringern und zurücksetzen können."
Target: `BlazorMAS/Components/Pages/Counter.razor` (`@page "/counter"`, Interactive Server). Existing: `private int currentCount`, `IncrementCount()`, one "Click me" button.

## DDD Glossary (Ubiquitous Language)
No Domain layer is introduced (decision D1); terms describe UI component state and operations. "DDD Type" is therefore "n/a" where no domain type exists.

| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Counter | The Counter page/component holding the current count in its own state | n/a (Blazor component) |
| Count | Current integer value shown as "Current count: N"; always in [0, int.MaxValue] | n/a (component state `currentCount`) |
| Increment | Operation that raises Count by 1 (existing "Click me" button) | n/a (component method) |
| Decrement | Operation that lowers Count by 1; not possible at 0 | n/a (component method) |
| Reset | Operation that sets Count back to 0 | n/a (component method) |
| InitialCount | public [Parameter] test hook that sets the starting Count once on first parameter set | n/a (Blazor component parameter) |

## Use Cases

### UC-01: IncrementCount (existing, behavior extended with upper-bound guard)
- **Actor:** Anonymous User
- **Precondition:** Counter page is open; Count < int.MaxValue
- **Steps:**
  1. User clicks the "Click me" button
  2. Count increases by 1
- **Success:** Displayed Count is previous value + 1
- **Test derivation:**
  - HAPPY PATH → `Counter_UC01_Increment_FromZero_ShowsOne`
  - EC-01a → `Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled`
  - EC-01b → `Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero`

### UC-02: DecrementCount
- **Actor:** Anonymous User
- **Precondition:** Counter page is open; Count > 0
- **Steps:**
  1. User clicks the "Decrement" button
  2. Count decreases by 1
- **Success:** Displayed Count is previous value − 1 and never below 0
- **Test derivation:**
  - HAPPY PATH → `Counter_UC02_Decrement_FromTwo_ShowsOne`
  - EC-02a → `Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled`
  - EC-02b → `Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled`

### UC-03: ResetCount
- **Actor:** Anonymous User
- **Precondition:** Counter page is open; Count > 0
- **Steps:**
  1. User clicks the "Reset" button
  2. Count is set to 0 (no confirmation dialog)
- **Success:** Displayed Count is 0
- **Test derivation:**
  - HAPPY PATH → `Counter_UC03_Reset_FromFive_ShowsZero`
  - EC-03a → `Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled`
  - EC-03b → `Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled`

## Edge Cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01a | UC-01 | Count == int.MaxValue | "Click me" (Increment) button is disabled; no overflow |
| EC-01b | UC-01 | InitialCount < 0 | Count starts at 0 |
| EC-02a | UC-02 | Count == 0 | "Decrement" button is disabled; Count cannot become negative |
| EC-02b | UC-02 | Decrement brings Count to 0 | "Decrement" button becomes disabled immediately |
| EC-03a | UC-03 | Count == 0 | "Reset" button is disabled |
| EC-03b | UC-03 | Reset performed | Count is 0; "Decrement" and "Reset" buttons are disabled |

## UI Requirements
- Labels (English, per existing UI): existing "Click me" stays unchanged; new buttons "Decrement" and "Reset".
- Layout: all three buttons side by side in one row below the Count line, in the order "Click me" | "Decrement" | "Reset".
- Styling (Bootstrap): "Click me" `btn btn-primary` (unchanged), "Decrement" `btn btn-secondary`, "Reset" `btn btn-outline-danger`.
- Accessibility: native `<button>` elements with visible text only; existing `role="status"` on the Count paragraph stays. No extra `aria-label`, `aria-live` or keyboard shortcuts.
- Step size is fixed at 1; Count starts at 0.

## Security-Sensitive Use Cases
| Use Case | Reason | Review Required |
|----------|--------|-----------------|
| — | None. No authentication, no authorization, no user-supplied input, no data persistence. | No |

## Technical Constraints
- Hosting: unchanged / local; no new hosting requirements
- Authentication: none; page stays public
- Database: none; no persistence (Count lives in component state only — page reload or navigation resets it to 0)
- Architecture: logic stays in `Counter.razor` `@code`; no Domain/Application/Infrastructure projects are created
- Performance: no specific requirement
- Compliance: none
- Tests: new test project `BlazorMAS.Tests` (MSTest + bUnit) with component tests covering UC-01..UC-03 and EC-01a..EC-03b; test names follow the derivation above (`Counter_UCnn_...` / `Counter_ECnnx_...`)

## Out of Scope
- Persistence of Count (reload, navigation, circuit, database)
- Configurable step size, start value or maximum value (`InitialCount` exists only as a test hook; no UI exposes it)
- New projects Domain / Application / Infrastructure
- Keyboard shortcuts
- Localization (German or multi-language UI)
- Authentication / roles
- Confirmation dialog on Reset
- Multi-user / shared counter
