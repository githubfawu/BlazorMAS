---
type: decisions-log
plan_id: 20261107-weather-forecast
feature: Weather Forecast
status: complete
created: 2026-11-08
updated: 2026-11-08
tags: [feature, blazor, weather]
related: [README.md, architecture.md, obstacles.md, plan.md]
---

# Decisions — Weather Forecast

## Log

### 2026-11-08 — Deferred issues: skip (source: orchestrator-gate)

**Context:** Deferred medium/low review issues after R1–R4 and security review.
**Decision:** Gate "skip" — listed under Open Points in [README.md](./README.md#open-points).
**Rationale:** Not blocking; accepted by the human.

### 2026-11-08 — Security review, all slices (source: security-reviewer)

**Context:** Security review over all slices: 0 critical / 1 important / 6 suggestions.
**Decision:** Gate "ok". Finding 01-S (important, no global rate limiter on outbound Open-Meteo HTTP clients) accepted as open.
**Rationale:** Gate text only; see Open Points.

### 2026-11-08 — Review R4 (S08, S09) (source: reviewer)

**Context:** 0 critical / 0 high / 2 medium / 3 low.
**Decision:** Gate auto (no critical/high).
**Rationale:** No critical/high findings.

### 2026-11-08 — Review R3 (S06, S07) (source: reviewer)

**Context:** 1 high / 2 medium / 4 low.
**Decision:** Gate "Fix R3-01" → fix: R3-01 resolved (delta review ok).
**Rationale:** High finding blocked the batch. See [obstacles.md](./obstacles.md).

### 2026-11-08 — Review R2 (S03, S04, S05) (source: reviewer)

**Context:** 0 critical / 0 high / 5 medium / 4 low.
**Decision:** Gate auto (no critical/high).
**Rationale:** No critical/high findings.

### 2026-11-08 — Review R1 (S00, S01, S02): UI may use Domain value objects/exceptions (source: orchestrator-gate)

**Context:** 1 critical / 1 high / 1 medium / 2 low. R1-01: UI imports `BlazorMAS.Domain.Locations` and `BlazorMAS.Domain.Exceptions` instead of DTOs (plan decision S01-3).
**Decision:** Gate "A": R1-01 accepted as designed, UI may use Domain value objects/exceptions read-only; R1-02 deferred. Human confirmed an ADR.
**Rationale:** Alternative considered: `LocationDto` plus an Application-level exception.
**Related ADR:** [0001](../../adr/0001-ui-may-use-domain-value-objects-and-exceptions.md)

### 2026-11-07 — Plan approval (source: planner)

**Context:** Plan `20261107-weather-forecast` with slices S00–S09 in 7 waves and review batches R1–R4.
**Decision:** Plan approved; see [plan.md](./plan.md).
**Rationale:** Vertical slices derived from UC-01–UC-04.
