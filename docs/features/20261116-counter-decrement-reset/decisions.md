---
type: decisions-log
plan_id: 20261116-counter-decrement-reset
feature: Counter: Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor]
related: [README.md, architecture.md, requirements.md, plan.md]
---
# Decisions — Counter: Decrement & Reset

Single running log, newest first. Gate entries quote the literal gate text supplied by the
orchestrator only — never expanded.

## Log

### 2026-11-16 — Security review over all slices (source: security-reviewer)

**Context:** One security review across S00–S03; no slice was security-sensitive
([Requirements](./requirements.md)).
**Decision:** gate: "auto (no critical/important)" — 0 critical/important, 2 suggestions.
**Rationale:** No authentication, authorization, user-supplied input, or persistence.
**Related ADR:** none

### 2026-11-16 — Review batch R2: S02-decrement-count, S03-reset-count (source: orchestrator-gate)

**Context:** The two new Counter buttons ("Decrement", "Reset") and their tests.
**Decision:** review: 0 critical/high, 1 medium, 3 low | literal gate text: `auto (no critical/high)`.
**Rationale:** No critical/high findings; batch passed automatically.
**Related ADR:** none

### 2026-11-16 — Review batch R1: S00-setup, S01-increment-count (source: orchestrator-gate)

**Context:** Test infrastructure plus the change to existing Increment including the `InitialCount`
test hook.
**Decision:** review: 0 critical/high, 2 medium, 2 low | literal gate text: `auto (no critical/high)`.
**Rationale:** No critical/high findings; batch passed automatically.
**Related ADR:** none

### 2026-11-16 — Deferred issues skipped (source: human, orchestrator-gate)

**Context:** Medium/low/suggestion findings from R1, R2 and the security review were offered for fixing.
**Decision:** gate: "skip" — the user skipped all 10 items.
**Rationale:** Human chose to defer; the items are listed verbatim under
[README → Open Points](./README.md#open-points).
**Related ADR:** none

### 2026-11-16 — Plan approved, revision 1 (source: human, planner)

**Context:** `plan_id=20261116-counter-decrement-reset` approved with four slices in four sequential
waves (all UI slices edit the same `Counter.razor`).
**Decision:** D1 — no Domain/Application/Infrastructure projects; logic stays in `Counter.razor`
`@code`. Real names: solution `BlazorMAS.slnx`, UI project `BlazorMAS`, test project `BlazorMAS.Tests`.
**Rationale:** Requirements' Technical Constraints; KISS for component-local state.
**Related ADR:** none

### 2026-11-16 — `InitialCount` as public `[Parameter]` test hook (source: human)

**Context:** Tests need a way to reach non-zero start values deterministically.
**Decision:** `public [Parameter] public int InitialCount`, applied once in `OnInitialized` (never in
`OnParametersSet`); negative values clamped to 0, which added EC-01b. Not exposed by any UI.
**Rationale:** Test hook only; keeps UI free of start-value configuration (Out of Scope).
**Related ADR:** none

### 2026-11-16 — Button order and styling (source: human)

**Context:** Three buttons in one row below the Count line.
**Decision:** order "Click me" | "Decrement" | "Reset"; `btn btn-primary` unchanged,
`btn btn-secondary`, `btn btn-outline-danger`; inline siblings, no wrapper.
**Rationale:** Existing "Click me" untouched; Bootstrap defaults from the template.
**Related ADR:** none

### 2026-11-16 — UC-02/UC-03 tests reach start values by clicking (source: human)

**Context:** Whether tests use the `InitialCount` hook or clicks to reach Count 2 / 5.
**Decision:** reach start values via Increment clicks; the hook is used only for EC-01a/EC-01b.
**Rationale:** Exercises the real user path for the happy paths.
**Related ADR:** none

### 2026-11-16 — Slice context copied manually, no Expand-SliceContext script (source: human)

**Context:** How each slice file receives its requirement context.
**Decision:** context copied into each `docs/_work/slices/*.md` between
`<!-- context:begin -->` / `<!-- context:end -->`; no script.
**Rationale:** KISS — one-off feature, no tooling investment.
**Related ADR:** none

### 2026-11-16 — Test project SDK and packages (source: human)

**Context:** The plan named `MSTest.Sdk`; the created project uses a different combination.
**Decision:** `BlazorMAS.Tests` uses `Microsoft.NET.Sdk` with MSTest 4.0.2 and bUnit 2.15.2.
**Rationale:** User-approved deviation; noted as open point R1-04 in
[README → Open Points](./README.md#open-points).
**Related ADR:** none
