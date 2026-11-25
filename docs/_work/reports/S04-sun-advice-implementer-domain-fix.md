# Report — S04-sun-advice / implementer / domain (mode=fix)

✅ LAYER COMPLETE — S04-sun-advice / domain (mode=fix)
Files created: none
Files changed: `BlazorMAS/Weather/SunProtectionAdvice.cs`
Migration needed: no
Build check: ✅ 0 errors after 1 builds (`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q`, exit 0)

## Issues
- R2-05: fixed — Stufenzuordnung in `LevelFor` WHO/EC-konform korrigiert:
  - `uv <= 2` → `Low` (Text „keine Sonnencreme nötig")
  - `uv <= 5` → `Moderate` (Text „SPF 30, tagsüber eincremen")
  - `uv <= 7` → `High` (Text „SPF 30+, Mittagssonne meiden")
  - `uv <= 10` → `VeryHigh` (Text „SPF 50+, Hut & Schatten")
  - sonst → `Extreme` (Text „SPF 50+ zwingend, pralle Sonne meiden")
  - `TextFor` konsistent angepasst (neue Konstante `TEXT_VERY_HIGH` statt `TEXT_NONE`; deutsche Texte wortgleich aus UC-04).
  - XML-Doku der Enum-Member korrigiert: Low = niedrig 0–2, Moderate = mittel 3–5, High = hoch 6–7, VeryHigh = sehr hoch 8–10, Extreme = extrem 11+; `None` als reserviertes/ungenutztes Mitglied dokumentiert (nicht entfernt — Skeleton-Änderung, braucht menschliche Bestätigung).
  - `Derive(null)` bleibt `null`; negative Werte bleiben auf 0 geklemmt (`Math.Max(0d, ...)`) → jetzt `Low`.
  - Öffentliche Signaturen unverändert: `Derive(double?)`, `record SunProtectionAdvice(SunProtectionLevel Level, string Text)`.

## Notes
- `TextFor(SunProtectionLevel.None)` wirft jetzt `ArgumentOutOfRangeException` (reserviertes Mitglied, kein Text) — kann von `Derive` nie erreicht werden.
- Testdateien bewusst nicht angefasst (werden separat angepasst); bestehende Tests in `BlazorMAS.Tests/Weather/SunProtectionAdviceTests.cs`, die die alte Zuordnung erwarten, schlagen bis zur Anpassung fehl.

Assumptions: none
Blockers: none
Next: test-adjustment / build-fixer
