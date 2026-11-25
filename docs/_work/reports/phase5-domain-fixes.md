---
plan_id: 20261125-weather-forecast
phase: 5-finalize
mode: fix
scope: domain (S01-wx-model, S04-sun-advice)
date: 2026-11-25
---

# Phase 5 — Deferred Domain Fixes (S01 / S04)

✅ LAYER COMPLETE — phase5 / domain (mode=fix)

## Issues

- **R1-11**: fixed — `BlazorMAS/Weather/Location.cs:21` XML-Doku `Gebreitung` → `Breitengrad in Dezimalgrad (WGS84).`
- **R1-10**: fixed — `BlazorMAS/Weather/WeatherCondition.cs` (`SymbolPath`): redundanter Arm `WeatherCondition.Unknown => FALLBACK_ICON_PATH,` entfernt; `_ => FALLBACK_ICON_PATH` deckt `Unknown` weiterhin ab (Kommentarzusatz `// auch WeatherCondition.Unknown (decision 3)`). Verhalten unverändert.
- **R1-09 + R3-10**: fixed — `WeatherIcons.BASE_URL` gepinnt auf `https://cdn.jsdelivr.net/gh/Templarian/MaterialDesign@v7.4.47/svg/` (statt `@latest`). XML-Doku am Feld ergänzt: Version bewusst gepinnt für Caching/Reproduzierbarkeit; Upgrade = Tag gezielt hochziehen und Icon-Namen in `SymbolPath` prüfen. Hinweis R3-10 (Inline-`onerror` / CSP, IP-Weitergabe an jsDelivr) bleibt als Entscheidung offen — nicht Teil dieses Fixes.
- **R2-11**: fixed — `BlazorMAS/Weather/SunProtectionAdvice.cs` (`Derive`): Guard auf `if (uvIndexMax is null || double.IsNaN(uvIndexMax.Value)) return null;`. XML-Doku angepasst (`double.NaN` wie fehlende Daten → `null`). Verhindert zuvor fälschlich `Extreme` für `NaN`.

## Files changed

- `BlazorMAS/Weather/Location.cs`
- `BlazorMAS/Weather/WeatherCondition.cs`
- `BlazorMAS/Weather/SunProtectionAdvice.cs`

## Files created

- none

## Build check

- `dotnet build BlazorMAS/BlazorMAS.csproj -nologo --no-incremental -warnaserror` → ✅ Erfolgreich, 0 Fehler / 0 Warnungen (1 Versuch).

## Test files

- Keine Testdateien geändert (wie beauftragt). Erwartete Test-Anpassungen durch `unit-tester-blazor`:
  - `SunProtectionAdviceTests`: neuer Fall `Derive_NaN_ReturnsNull` (bzw. Analogie) für R2-11.
  - Bestehende Tests zu `FromWmoCode`/`SymbolPath`/`BASE_URL` unverändert gültig (Verhalten identisch).

## Assumptions

- R1-09: von der Aufgabe vorgeschlagener Tag `v7.4.47` übernommen; kein Abgleich mit dem upstream-Tag-Repository durchgeführt (offline). Falls der Tag nicht existiert, liefert das CDN 404 — beim nächsten UI-Smoke-Test prüfbar.

## Nachkorrektur R1-09 (2026-11-25, mode=fix)

- **R1-09 (nachträglich)**: nicht fixed — die GitHub-gepinnte URL war defekt. Verifiziert: das GitHub-Repo `Templarian/MaterialDesign` hat **keine Tags**, `https://cdn.jsdelivr.net/gh/Templarian/MaterialDesign@v7.4.47/svg/…` liefert HTTP 404.
- Korrigiert auf die npm-Variante: `WeatherIcons.BASE_URL = "https://cdn.jsdelivr.net/npm/@mdi/svg@7.4.47/svg/"` (verifiziert per HTTP 200 für `.../npm/@mdi/svg@7.4.47/svg/weather-sunny.svg`). XML-Doku angepasst (npm-Paket `@mdi/svg`, Version gepinnt; Hinweis, dass die GitHub-Variante nicht tag-bar ist). Symbolnamen/Pfade in `SymbolPath` unverändert.
- Build `dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q` → ✅ 0 Fehler / 0 Warnungen (1 Versuch).

## Blockers

- none

## Next

- `unit-tester-blazor` (NaN-Test für R2-11, ggf. Assertion auf gepinnte URL), danach `build-fixer` / `dotnet test`.
