✅ LAYER COMPLETE — S04-sun-advice / domain
Files created: BlazorMAS/Weather/SunProtectionAdvice.cs
Files changed: none
Migration needed: no
Build check: ✅ 0 errors after 1 builds (`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q`)
Assumptions: none — UC-04 table maps 8–10 → "sehr hoch" and 11+ → "extrem"; per the table there is no separate "very high" band, so `Derive` never returns `SunProtectionLevel.VeryHigh` (kept in the enum per the slice Skeleton, documented as reserved; its text falls back to the Extreme text).
Blockers: none
Next: tests (BlazorMAS.Tests/Weather/SunProtectionAdviceTests.cs) — UI binding to DailyWeather happens in S05

Notes for the reviewer:
- Skeleton contract kept exactly: enum members/order, sealed record signature, static `Derive(double?)`.
- Decision 1: band check via `Math.Ceiling` on the UV value, integer boundaries inclusive (≤2 / ≤5 / ≤7 / ≤10 / else).
- Decision 2: `uvIndexMax == null` → `null`.
- Decision 3: negative values clamped with `Math.Max(0d, …)` → `None`.
- Decision 4: German texts as `const string` next to the level mapping, verbatim from requirements UC-04.
- Pattern follows `BlazorMAS/Weather/WeatherCondition.cs` (enum + static text mapping, switch expressions, short German XML docs).
