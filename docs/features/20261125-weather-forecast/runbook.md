---
type: runbook
plan_id: 20261125-weather-forecast
pbi: ""
feature: Wetter-Prognose auf der Weather-Seite
status: complete
created: 2026-11-25
updated: 2026-11-25
tags: [feature, blazor, weather-forecast, weather-condition]
related: [README.md, architecture.md, decisions.md]
---

# Runbook — Wetter-Prognose

Keine Datenbank-Migration und kein Feature-Flag: das Feature braucht beim Deployment nur die
ausgehenden HTTPS-Zugriffe auf `api.open-meteo.com` und `geocoding-api.open-meteo.com`
(kein API-Key, keine Konfigurationsschlüssel).

## Icon-Assets aktualisieren (Asset-Upgrade)

Die 11 SVGs unter `BlazorMAS/wwwroot/img/weather/` stammen aus dem gepinnten npm-Paket
`@mdi/svg@7.4.47` (CC-BY 4.0). Bezugsquelle je Icon-Name:
`https://cdn.jsdelivr.net/npm/@mdi/svg@{version}/svg/{name}.svg`.

1. Neue Version bestimmen und die Icon-Namen in `WeatherCondition.SymbolPath()` gegen das Paket prüfen
   (umbenannte Icons würden zu 404 im Browser führen).
2. Die referenzierten SVGs nach `BlazorMAS/wwwroot/img/weather/` herunterladen; jede Datei auf
   HTTP 200 und Dateianfang `<svg` prüfen.
3. `WeatherIcons.BASE_URL` bleibt `"/img/weather/"` — app-relativ, ändern ist nicht nötig.
4. `dotnet build BlazorMAS.slnx` und die `/weather`-Seite mit einem bekannten Ort prüfen
   (Symbole auf allen Tageskarten, Fallback „unbekannt" bei unbekanntem WMO-Code).

Das Fallback-Asset `BlazorMAS/wwwroot/img/weather-unknown.svg` ist unabhängig davon und bleibt an seinem Platz.

## Rate-Limit beobachten

`RateLimitedHandler` kappt die ausgehende Rate prozessweit auf 500 Aufrufe/Minute
(`PERMIT_LIMIT`, `WINDOW` = 1 min). Bei erschöpftem Kontingent sehen Nutzer den Text
„Zu viele Wetteranfragen. Bitte in einer Minute erneut versuchen." — dieser Text bedeutet nicht,
dass Open-Meteo ablehnt, sondern dass wir selbst drosseln. Melde- oder Kapazitätserhöhung ist eine
Code-Änderung an `PERMIT_LIMIT`, keine Konfiguration.

## Deployment-Prüfung

- `AllowedHosts` in `appsettings.Production.json` auf die konkreten Hostnamen setzen (bekannter Punkt S10).
- HTTPS-Umleitung/HSTS sind aktiv; ausgehende Aufrufe sind HTTPS mit Timeout 10 s.
