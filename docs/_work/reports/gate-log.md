# Gate log — plan 20261116-counter-decrement-reset

| Batch | Scope | Result | Gate |
|-------|-------|--------|------|
| R1 (S00, S01) | review | 0 critical/high, 2 low (R1-01, R1-02) | auto (no critical/high) |
| R2 (S02, S03) | review | 0 critical/high, 2 low (R2-01, R2-02) | auto (no critical/high) |
| Phase 5 (full) | security | 0 critical, 0 important, 3 suggestions (S-01..S-03) | auto (no critical/important) |

## Deferred issues (collected for Phase 5 human gate)

**Human gate decision (2026-11-25): skip** — all 7 deferred issues kept as open points in the feature docs; no fix round performed.

- R1-01 | 🟢 low | tests | Test class naming `CounterIncrementTests`/`CounterDecrementTests`/`CounterResetTests` vs single-`CounterTests`-per-aggregate convention — plan-level naming choice, matches slice files verbatim.
- R1-02 | 🟢 low | tests | `BlazorMAS.Tests.csproj` uses `Microsoft.NET.Sdk` + MSTest package instead of the `MSTest.Sdk` wording in the S00 skeleton — functionally equivalent, matches current `dotnet new mstest` template. No action needed.
- R2-01 | 🟢 low | ui | `currentCount == 0` predicate written in 4 places in `Counter.razor`. Extract `IsAtZero` only if a 4th boundary-sensitive button is added.
- R2-02 | 🟢 low | ui | `ResetCount` has no code guard; comment says "no-op at 0" though it holds only by idempotency of `= 0`. Add guard or reword comment to "idempotent at 0".
- S-01 | 🟢 low | ui | `appsettings.json` `AllowedHosts: "*"` (template default, not feature-caused). Set real hosts before deploying.
- S-02 | 🟢 low | ui | HSTS 30-day template default in `Program.cs` (not feature-caused). Configure 365 days before production.
- S-03 | 🟢 low | ui | `/counter` is public by design but undocumented in code. Add `[AllowAnonymous]` once authentication exists.
