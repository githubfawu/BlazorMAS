---
type: feature-readme
plan_id: 20261125-weather-forecast
pbi: ""
feature: Wetter-Prognose auf der Weather-Seite
status: complete
created: 2026-11-25
updated: 2026-11-25
tags: [feature, blazor, weather-forecast, location, weather-condition, sun-protection-advice]
related: [architecture.md, decisions.md, obstacles.md, runbook.md, requirements.md, plan.md]
---

# Wetter-Prognose auf der Weather-Seite

Fünftages-Wettervorhersage (heute + 4 Folgetage) auf der bestehenden Seite `/weather`, ausgewählt
über eine Ortssuche. Datenquelle ist Open-Meteo (Forecast + Geocoding, ohne API-Key); Symbole kommen
aus den lokal self-hosted Material Design Icons. Das Feature ist vollständig anonym nutzbar.

Anforderungen: [Requirements (archiviert)](./requirements.md) · Umsetzung: [Plan (archiviert)](./plan.md) ·
Schichten/Flüsse: [Architecture](./architecture.md) · Entscheidungen: [Decisions](./decisions.md)

## Was das System tut

| ID | Fähigkeit | Ergebnis |
|----|-----------|----------|
| UC-01 SearchLocation | Ortssuche über Freitext oder Postleitzahl (alle Länder), Debounce 300 ms, Abbruch laufender Suchen, max. 10 `Location`-Vorschläge | Ein `Location` liegt als Auswahl vor |
| UC-02 LoadWeatherForecast | Abruf und Mapping für Breite/Länge des `Location` → `WeatherForecast` mit fünf `DailyWeather` und `WeatherCondition` (WMO-Code → Symbol/Text); aktuelle Temperatur für den heutigen Tag | Fünf Tageskarten mit °C, Symbol, Wind-/Böenspitze, UV-Index, `SunProtectionAdvice` |
| UC-03 ChangeLocation | Ortswechsel mit `WeatherCache` (10 min Gültigkeit pro `Location`) | ausschließlich die Daten des neuen `Location` werden angezeigt |
| UC-04 DeriveSunProtectionAdvice | Klassifikation des `DailyWeather.UvIndexMax` (0–2 / 3–5 / 6–7 / 8–10 / 11+) | `SunProtectionAdvice` mit Stufe und deutschem Text auf jeder Tageskarte |
| EC-01a | Sucheingabe nach Trim < 2 Zeichen | keine Geocoding-Anfrage, Hinweistext, Vorschlagsliste leer |
| EC-02a | HTTP-Fehler, Timeout (10 s), ungültige Antwort, erschöpftes Rate-Limit | `WeatherServiceException`, Fehlermeldung mit „Erneut versuchen", Seite und bisherige Daten bleiben erhalten |

Bewusst außerhalb des Scopes: Stundenverlauf/Niederschlag, >5 Tage, Favoriten/gespeicherte Orte,
Browser-Geolocation, Einheiten-/Sprachumschalter, Auto-Refresh, Persistenz über Reload hinaus.

## Test Results

Quelle: eigener Lauf `dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj` am 2026-11-25
(endeckend mit `docs/_work/reports/phase5-security-tests.md`).

| Total | Passed | Failed | Skipped |
|-------|--------|--------|---------|
| 90 | 90 | 0 | 0 |

Full-Build `dotnet build BlazorMAS.slnx --no-incremental`: 0 errors / 0 warnings
(`docs/_work/reports/phase5-build-fixer-2.md`).

## Review-Gates

| Batch | Slices | Ergebnis | Gate |
|-------|--------|----------|------|
| R1 | S00, S01, S02 | 0 critical / 3 high | Mensch: „fix" → alle High gefixt + 2 Folgereparaturen → Delta ok, 8 deferred |
| R2 | S03, S04 | 0 critical / 5 high | Mensch: „fix" → R2-01..05 (+R2-09) gefixt → Delta ok, R2-11 deferred |
| R3 | S05, S06 | 0 critical / 1 high | Mensch: „ok" → 11 deferred |
| Phase 5 | alle | alle deferred aus R1/R2/R3 gefixt | R1-07 superseded; R1-04/R2-08 abgelehnt (siehe [Decisions](./decisions.md)) |
| Security (scope=full) | alle | 0 critical / 2 important | Mensch: „Beide fixen" → S-01 und S-02 gefixt; S03–S10 (Low) deferred |

Details in [Decisions](./decisions.md), aufgetretene Blocker in [Obstacles](./obstacles.md),
Betriebsschritte in [Runbook](./runbook.md).

## Bekannte Punkte und Ausblick

Verschobene Security-Vorschläge (Low, bewusst nicht umgesetzt):

- **S03** Suchfeld ohne Höchstlänge — nur die SignalR-Nachrichtengröße begrenzt die Eingabe.
- **S04** HttpClientFactory-Logging der Request-URI — Query-Redaction nicht im Projekt verifiziert (PII).
- **S05** `IMemoryCache` ohne `SizeLimit` — Speicher wächst mit der Zahl gewählter Orte (TTL 10 min).
- **S06** `ParseDate` übernimmt einen unbekannten String aus der API-Antwort in die Exception-Message (Log-Injection).
- **S07** Inline-`onerror` in `ForecastDayCard` steht einer strikten CSP entgegen; aktuell ist keine CSP gesetzt.
- **S08** Breiten-/Längengrad aus der Geocoding-Antwort werden nicht auf ihren Wertebereich geprüft.
- **S09** Kein Code-Hinweis darauf, dass `/weather` bewusst öffentlich ist (bei späterer Auth ergänzen).
- **S10** `AllowedHosts: "*"` (Template-Standard) — in Production auf konkrete Hostnamen setzen.

Abgelehnte Review-Punkte: **R1-04** und **R2-08** (fehlende Tests für `GeocodingService` /
`OpenMeteoWeatherApi`) — Repo-Konvention „hand-written fakes only, keine `HttpMessageHandler`-Stubs"
für Service-Tests; Begründung in [Decisions](./decisions.md).

Mögliche nächste Schritte (nicht beauftragt): CSP einführen (setzt S07 voraus), Geocoding-Ergebnisse
kurz cachen, Icon-Asset-Upgrade als Wartungsschritt (siehe [Runbook](./runbook.md)).
