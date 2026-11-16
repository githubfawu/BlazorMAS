# Decisions

## Approval

Approved on 2026-11-16 as part of the counter feature enhancement.

## Review Log

### Review Batch R1 (S00, S01)
- **Date:** 2026-11-16
- **Review:** 0 critical / 1 high / 1 medium / 3 low
- **Gate:** "fix" (R1-01: EC-01a test now clicks the disabled button and asserts the exact count)
- **Delta Review:** no critical/high remaining

### Review Batch R2 (S02, S03)
- **Date:** 2026-11-16
- **Review:** 0 critical / 1 high / 1 medium / 2 low
- **Gate:** "fix R2-01" (EC-02a test now clicks the disabled button and asserts "Current count: 0")
- **Delta Review:** no critical/high remaining

### Security Review
- **Date:** 2026-11-16
- **Review:** 0 critical / 0 important / 3 suggestions
- **Gate:** auto (no critical/important)

## Gate Text

- R1-01: EC-01a test now clicks the disabled button and asserts the exact count
- R2-01: EC-02a test now clicks the disabled button and asserts "Current count: 0"
- Security: auto (no critical/important)

## Open Points

- R1-02 (S01 tests): substring assert "Current count: 1" also matches "Current count: 10"; use exact match (same in R2-06 for S02/S03 tests).
- R1-03 (S01 ui): replace if/else clamp in OnInitialized with Math.Max(0, InitialCount).
- R1-04 (S00 tests): test csproj uses Microsoft.NET.Sdk + MSTest metapackage instead of MSTest.Sdk style from the slice skeleton; works either way.
- R1-05 (S01 tests): redundant MSTest using; use selector button.btn-primary.
- R1-06 (S01 tests): EC-01a test name no longer matches what it asserts.
- R2-02 (S01 tests): comment at CounterIncrementTests.cs:40 wrongly says the click exercises the overflow guard.
- R2-03 (S01/S02 ui): guards in IncrementCount/DecrementCount are untested defensive code — bUnit does not dispatch clicks on disabled buttons (verified by mutation check for DecrementCount only; IncrementCount concluded by analogy). EC-01a/EC-02a verify disabled state + unchanged count only. Keep guards (server-side enforcement; disabled is browser-only).
- R2-04 (S02 tests): UC-02/EC-02b set Count via InitialCount instead of clicking "Click me" twice (slice decision 5).
- R2-05 (S02 tests): EC-02b reuses one button reference across re-renders.
- Security suggestions: S-01 comment that InitialCount is a test-only hook not to be bound to query/route; S-02 add AllowAnonymous marker when authentication is introduced; S-03 run dotnet list package --vulnerable in CI.