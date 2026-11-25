# SECURITY-FIX S01 — Material-Design-Icons lokal self-hosted

plan_id: 20261125-weather-forecast · slice: S01-wx-model · layer: domain · mode: fix (nutzerfreigegeben)

## Grund

DSGVO: Bei CDN-Auslieferung von `cdn.jsdelivr.net` senden Browser-Besucher IP und User-Agent an
einen Dritten (jsDelivr). Icons werden daher aus dem gepinnten npm-Paket `@mdi/svg@7.4.47`
heruntergeladen und app-relativ aus `wwwroot/img/weather/` ausgeliefert.

## 1. Download der SVGs (verifiziert: HTTP 200, Dateianfang `<svg`)

Alle 11 Icon-Namen, die `WeatherConditionInfo.SymbolPath` referenziert, bezogen aus
`https://cdn.jsdelivr.net/npm/@mdi/svg@7.4.47/svg/{name}.svg` → `BlazorMAS/wwwroot/img/weather/`:

| # | Datei | Größe (Bytes) |
|---|-------|---------------|
| 1 | weather-sunny.svg | 747 |
| 2 | weather-partly-cloudy.svg | 968 |
| 3 | weather-cloudy.svg | 369 |
| 4 | weather-fog.svg | 625 |
| 5 | weather-rainy.svg | 897 |
| 6 | weather-snowy-rainy.svg | 1117 |
| 7 | weather-pouring.svg | 1015 |
| 8 | weather-snowy.svg | 966 |
| 9 | weather-snowy-heavy.svg | 1564 |
| 10 | weather-lightning.svg | 469 |
| 11 | weather-lightning-rainy.svg | 660 |

11/11 Dateien: HTTP 200, Anfang `<svg`. Gesamtgröße 9 397 Bytes. Das bestehende lokale
Fallback-Asset `wwwroot/img/weather-unknown.svg` bleibt unverändert an seinem Platz.

## 2. Code-Änderungen

- `BlazorMAS/Weather/WeatherCondition.cs`
  - `WeatherIcons.BASE_URL`: `https://cdn.jsdelivr.net/npm/@mdi/svg@7.4.47/svg/` → `"/img/weather/"`
    (app-relativ — bestehende Konvention "führender `/` = app-relativ" unverändert).
  - XML-Doc von `WeatherIcons`/`BASE_URL` ergänzt: Material Design Icons (Templarian),
    `@mdi/svg@7.4.47`, CC-BY 4.0, lokal self-hosted unter `wwwroot/img/weather/`;
    Attribution zusätzlich im UI-Footer; Upgrade-Hinweis (Dateien ersetzen, Icon-Namen prüfen).
  - `SymbolPath()`-Logik und `FALLBACK_ICON_PATH`: unverändert.
- `BlazorMAS/Components/Weather/ForecastDayCard.razor`: unverändert — die Verknüpfung
  `WeatherIcons.BASE_URL + SymbolPath()` ergibt jetzt automatisch `/img/weather/{name}.svg`;
  der Fallback-Zweig (Pfad mit führendem `/`) bleibt korrekt.

## 3. Build

`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q` → ✅ 0 Fehler, 0 Warnungen.

## 4. Tests

Keine Testanpassungen nötig: `BlazorMAS.Tests/Weather/WeatherConditionTests.cs` behauptet die
jsDelivr-URL nirgends hart — geprüft werden nur die relativen Dateinamen aus `SymbolPath()`
(`weather-sunny.svg` …) und der app-relative Fallback `/img/weather-unknown.svg`. Beide
Erwartungen bleiben gültig.

## Annahmen

- Attribution im UI-Footer (`Weather.razor` Zeile 49 nennt weiterhin "via jsDelivr" als
  Bezugsquelle der Icons) bleibt als Herkunfts-/Lizenznachweis bestehen; die Nennung der
  Bezugsquelle ist für CC-BY 4.0 korrekt und kein Datenschutzproblem.

Blockers: none
