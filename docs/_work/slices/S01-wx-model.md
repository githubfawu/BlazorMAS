# S01-wx-model — WeatherCondition, Location, WeatherServiceException (Fundament zu UC-02)
plan_id: 20261125-weather-forecast | wave: 1 | review batch: R1 | depends on: — | security-sensitive: no
context: UC-02 | - | Location, WeatherCondition, WeatherServiceException | tests: -
skeleton: 1202 chars | critical: 0 chars | TODOs: 3

## Scope
Modell-Fundament für UC-02 (Schritt 2) und UC-01 (Ergebnis der Suche): nur `Location` (VO),
`WeatherCondition` (WMO-Code → Symbol/Text) und `WeatherServiceException`. Aggregat und
JSON-Mapping folgen in S03. Der Unit-Tester leitet aus UC-02 einen reinen Mapping-Test
WMO-Code → Symbol/Text ab (Naming-Regel); die drei in requirements genannten UC-02-Tests gehören zu S03.

## Decisions
1. Namespace aller Wetter-Typen: `BlazorMAS.Weather` (Ordner `BlazorMAS/Weather/`, Entscheidung D1 — kein neues Projekt).
2. `WeatherCondition`: enum, Rohwert = WMO-Code (0–99); nicht abbildbare Codes → Member `Unknown`, Text "unbekannt", neutrales Symbol.
3. Symbole: SVG der offenen `open-meteo/icons` via jsDelivr-CDN. `SymbolPath` liefert den Pfad relativ zu `WeatherIcons.BASE_URL`; exakte Dateinamen beim Implementieren gegen das Icon-Repo prüfen. Fallback: lokales `wwwroot/img/weather-unknown.svg` (neu, nur Asset).
4. `Location` = `sealed record` mit Value Equality (Name, Region, Land, PLZ optional, Breite/Länge) — dient in S04 als Cache-Key.
5. `WeatherServiceException`: eine Klasse für alle Beschaffungsfehler (Ort nicht gefunden, API nicht erreichbar, ungültige Antwort) — keine Unter-Klassen.

## Files per Layer
- domain: `BlazorMAS/Weather/Location.cs` (new — VO per Glossary), `BlazorMAS/Weather/WeatherCondition.cs` (new — enum + Symbol-/Text-Mapping + `WeatherIcons.BASE_URL`), `BlazorMAS/Weather/WeatherServiceException.cs` (new), `BlazorMAS/wwwroot/img/weather-unknown.svg` (new — Fallback-Asset)
- tests: `BlazorMAS.Tests/Weather/WeatherConditionTests.cs` (new — abgeleiteter WMO-Mapping-Test)

## Reference (one existing file per layer to copy the pattern from)
- domain: none | tests: none (kein vergleichbarer Code im Repo)

## Uses (real files from earlier slices — paths only)
- none

## Skeleton (contracts only)
### `BlazorMAS/Weather/Location.cs` (domain)
```csharp
namespace BlazorMAS.Weather;

public sealed record Location
{
    public required string Name { get; init; }
    public string? Region { get; init; }
    public string? Country { get; init; }
    public string? PostalCode { get; init; }
    public required double Latitude { get; init; }
    public required double Longitude { get; init; }
}
```
### `BlazorMAS/Weather/WeatherCondition.cs` (domain)
```csharp
namespace BlazorMAS.Weather;

public enum WeatherCondition { /* Member = WMO-Codes 0–99 + Unknown */ } // TODO: UC-02; decision 2

public static class WeatherConditionInfo
{
    public static string SymbolPath(this WeatherCondition c) => throw new NotImplementedException(); // TODO: UC-02; decision 3
    public static string Description(this WeatherCondition c) => throw new NotImplementedException(); // TODO: UC-02; decision 2
}

public static class WeatherIcons
{
    public const string BASE_URL = "https://cdn.jsdelivr.net/gh/open-meteo/icons@main/"; // decision 3
}
```
### `BlazorMAS/Weather/WeatherServiceException.cs` (domain)
```csharp
namespace BlazorMAS.Weather;

public sealed class WeatherServiceException : Exception
{
    public WeatherServiceException(string message) : base(message) { }
    public WeatherServiceException(string message, Exception inner) : base(message, inner) { }
}
```

## Critical code
none
