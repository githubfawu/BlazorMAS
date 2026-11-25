# S04-sun-advice — UC-04 DeriveSunProtectionAdvice
plan_id: 20261125-weather-forecast | wave: 2 | review batch: R2 | depends on: S00-setup | security-sensitive: no
context: UC-04 | - | SunProtectionAdvice, DailyWeather | tests: UC-04
skeleton: 364 chars | critical: 0 chars | TODOs: 1

## Scope
Reine Domänenlogik: `SunProtectionAdvice` (VO) mit Stufe + deutschem Text, abgeleitet aus einem
UV-Index-Wert. Kein UI und kein Anbinden an `DailyWeather` in diesem Slice — die Tageskarte ruft
`SunProtectionAdvice.Derive(...)` in S05 auf.

## Decisions
1. Stufen und Texte exakt aus der Klassifikationstabelle in UC-04 (WHO/EC, Fixed-Level):
   0–2 / 3–5 / 6–7 / 8–10 / 11+. Grenzen sind ganzzahlig inclusive; für Werte dazwischen
   (z. B. 2.5) gilt: Aufrunden auf die nächsthöhere Stufe, d. h. Vergleich über `Math.Ceiling`.
2. `uvIndexMax == null` (fehlende UV-Daten) → Rückgabe `null`; die UI zeigt dann "k/A" ohne
   Empfehlung (in requirements als "behandelt, ohne EC-ID" gelistet).
3. Negative UV-Werte wie 0 behandeln (Stufe niedrig).
4. `SunProtectionLevel` ist ein enum im Namespace `BlazorMAS.Weather`; der deutsche Text liegt als
   `const string` bei der Stufe — keine Ressourcendatei.

## Files per Layer
- domain: `BlazorMAS/Weather/SunProtectionAdvice.cs` (new — VO + `SunProtectionLevel` enum in derselben Datei)
- tests: `BlazorMAS.Tests/Weather/SunProtectionAdviceTests.cs` (new)

## Reference (one existing file per layer to copy the pattern from)
- domain: `BlazorMAS/Weather/WeatherCondition.cs` (S01 — enum + Text-Mapping) | tests: `BlazorMAS.Tests/Weather/WeatherConditionTests.cs` (S01)

## Uses (real files from earlier slices — paths only)
- S01: `BlazorMAS/Weather/WeatherCondition.cs` (Muster enum → Text)

## Skeleton (contracts only)
### `BlazorMAS/Weather/SunProtectionAdvice.cs` (domain)
```csharp
namespace BlazorMAS.Weather;

public enum SunProtectionLevel { None, Low, Moderate, High, VeryHigh, Extreme } // decision 1

public sealed record SunProtectionAdvice(SunProtectionLevel Level, string Text)
{
    public static SunProtectionAdvice? Derive(double? uvIndexMax)
        => throw new NotImplementedException(); // TODO: UC-04; decisions 1, 2, 3
}
```

## Critical code
none — die Stufengrenzen stehen vollständig in der UC-04-Tabelle des Kontextblocks.
