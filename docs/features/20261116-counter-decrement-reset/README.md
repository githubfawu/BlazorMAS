---
type: feature-readme
plan_id: 20261116-counter-decrement-reset
feature: Counter Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-25
tags: [feature, blazor]
related: [architecture.md, decisions.md, requirements.md, plan.md]
---

# Counter: Decrement & Reset

The Counter page (`/counter`, Blazor Web App, Interactive Server) now offers three operations on the
Count: **Increment** (existing "Click me"), **Decrement**, and **Reset**. Count is always within
`[0, int.MaxValue]`; boundary operations are blocked both by `disabled` button bindings and by code
guards. There is no persistence — Count lives in component state and returns to 0 on reload or
navigation.

Per decision **D1** (see [decisions.md](./decisions.md)), no Domain/Application/Infrastructure
projects were introduced: all logic stays in `Counter.razor` `@code`. See
[architecture.md](./architecture.md).

Archived inputs: [requirements.md](./requirements.md) (glossary, UC/EC IDs) and
[plan.md](./plan.md) (slices S00–S03).

## Ubiquitous Language

| Term | Meaning in this system |
|------|------------------------|
| Counter | The Counter page/component holding the current count in its own state |
| Count | Current integer value shown as "Current count: N"; always in [0, int.MaxValue] |
| Increment | Operation that raises Count by 1 (existing "Click me" button) |
| Decrement | Operation that lowers Count by 1; not possible at 0 |
| Reset | Operation that sets Count back to 0 |
| InitialCount | public `[Parameter]` test hook that sets the starting Count once on first parameter set; not exposed by any UI |

## Use Cases

### UC-01: IncrementCount (existing, extended with upper-bound guard)
User clicks "Click me" (`btn btn-primary`); Count increases by 1.
- **EC-01a** — at `Count == int.MaxValue` the Increment button is disabled; no overflow.
- **EC-01b** — a negative `InitialCount` is clamped: Count starts at 0.

### UC-02: DecrementCount
User clicks "Decrement" (`btn btn-secondary`); Count decreases by 1 and never goes below 0.
- **EC-02a** — at `Count == 0` the Decrement button is disabled.
- **EC-02b** — when Decrement brings Count to 0, the Decrement button becomes disabled immediately.

### UC-03: ResetCount
User clicks "Reset" (`btn btn-outline-danger`); Count is set to 0 directly, no confirmation dialog.
- **EC-03a** — at `Count == 0` the Reset button is disabled.
- **EC-03b** — after Reset, both Decrement and Reset buttons are disabled.

UI: the three native `<button>` elements sit side by side in one row below the Count line, in the
order "Click me" | "Decrement" | "Reset". Step size is fixed at 1; Count starts at 0. No extra
`aria-*` attributes or keyboard shortcuts (see [requirements.md](./requirements.md) §UI Requirements).

## Out of Scope

Persistence of Count; configurable step/start/maximum (`InitialCount` is a test hook only); new
Domain/Application/Infrastructure projects; keyboard shortcuts; localization; authentication/roles;
confirmation dialog on Reset; multi-user/shared counter.

## Testing Strategy

Component tests only (MSTest 4.0.2 + bUnit 2.15.2, `BlazorMAS.Tests`, net10.0). Test classes mirror
the slices (`CounterIncrementTests` / `CounterDecrementTests` / `CounterResetTests`); test names are
derived directly from UC/EC IDs (`Counter_UCnn_...` / `Counter_ECnnx_...`). Tests render `Counter`
via bUnit 2 `BunitContext`, locate buttons by CSS class, and read Count from `p[role=status]`.
UC-02/UC-03 reach their start values by clicking "Click me" (2× / 5×); only EC-01a/EC-01b use the
`InitialCount` hook.

### Test Results (Phase 5 full run, `dotnet test BlazorMAS.slnx`)

| Total | Passed | Failed | Skipped |
|-------|--------|--------|---------|
| 9 | 9 | 0 | 0 |

All 9 tests map 1:1 to UC-01..UC-03 happy paths and EC-01a..EC-03b (full-suite coverage table in the
ephemeral `docs/_work/reports/full-unit-tester.md`). Solution build: 0 errors, 0 warnings.

## How to Run

```
dotnet build BlazorMAS.slnx
dotnet test BlazorMAS.slnx
dotnet run --project BlazorMAS     # then open /counter
```

## Review Outcome

R1 (S00, S01) and R2 (S02, S03) auto-approved (0 critical/high); full security review auto-approved
(0 critical, 0 important). Details in [decisions.md](./decisions.md).

## Open Points

Deferred 🟢 issues kept unfixed by the Phase 5 human gate (user chose SKIP, 2026-11-25), verbatim
from the feature's gate log (`docs/_work/reports/gate-log.md`, ephemeral):

- **R1-01** | 🟢 low | tests | Test class naming `CounterIncrementTests`/`CounterDecrementTests`/`CounterResetTests` vs single-`CounterTests`-per-aggregate convention — plan-level naming choice, matches slice files verbatim.
- **R1-02** | 🟢 low | tests | `BlazorMAS.Tests.csproj` uses `Microsoft.NET.Sdk` + MSTest package instead of the `MSTest.Sdk` wording in the S00 skeleton — functionally equivalent, matches current `dotnet new mstest` template. No action needed.
- **R2-01** | 🟢 low | ui | `currentCount == 0` predicate written in 4 places in `Counter.razor`. Extract `IsAtZero` only if a 4th boundary-sensitive button is added.
- **R2-02** | 🟢 low | ui | `ResetCount` has no code guard; comment says "no-op at 0" though it holds only by idempotency of `= 0`. Add guard or reword comment to "idempotent at 0".
- **S-01** | 🟢 low | ui | `appsettings.json` `AllowedHosts: "*"` (template default, not feature-caused). Set real hosts before deploying.
- **S-02** | 🟢 low | ui | HSTS 30-day template default in `Program.cs` (not feature-caused). Configure 365 days before production.
- **S-03** | 🟢 low | ui | `/counter` is public by design but undocumented in code. Add `[AllowAnonymous]` once authentication exists.
