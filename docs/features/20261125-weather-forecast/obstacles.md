---
type: obstacles-log
plan_id: 20261125-weather-forecast
pbi: ""
feature: Wetter-Prognose auf der Weather-Seite
status: complete
created: 2026-11-25
updated: 2026-11-25
tags: [feature, blazor, weather-forecast, location, weather-condition, sun-protection-advice]
related: [README.md, decisions.md, plan.md]
---

# Obstacles — Wetter-Prognose

Nur tatsächlich aufgetretene und überwundene Blocker, neueste zuerst.

### 2026-11-25 — R1-Fixes unvollständig (R1-12/R1-13)

**Root cause:** Die Extraktion aus R1-01/R1-02 verlagerte die Komplexität nur (`RunDebouncedSearchAsync`
≈ 6; `OnKeyDownAsync`-Cases/`when`-Guards unverändert ≈ 8) — die Delta-Prüfung fand R1-02 „NICHT behoben".
**Resolution:** Redundanten Cancellation-Check entfernt (der `Task.Delay(…, ct)` wirft bereits), Guards in
`MoveActiveIndex`/`SelectActiveAsync` gezogen; danach erneute Delta-Prüfung ok. Kein neues Gate, da es sich
um dieselben Fix-now-Items handelte.

### 2026-11-25 — Icon-URLs: 404 durch doppeltes `svg/`-Präfix, dann unpinned `@latest`

**Root cause:** `SymbolPath()` lieferte Pfade mit `svg/`-Präfix, `BASE_URL` endete bereits auf `/svg/`
→ `.../svg/svg/weather-sunny.svg` (404). Zusätzlich war die CDN-Version `@latest` unpinned (R1-09).
**Resolution:** Präfix aus allen Pfaden entfernt, Version gepinnt und die URL per HTTP 200 verifiziert.
Aufgelöst wurde der Punkt schließlich durch das Self-Hosting (Security S-01): `BASE_URL = "/img/weather/"`,
R1-07 ist damit superseded.

### 2026-11-25 — Rate-Limiter-Tests nicht reproduzierbar (Reihenfolge)

**Root cause:** `RateLimitedHandler.Limiter` ist eine statische `FixedWindowRateLimiter`-Instanz; ein
verbrauchtes Permit wird beim `Dispose` eines Leases nicht zurückgegeben, sondern erst mit dem Rollen des
Fensters neu aufgefüllt — Tests hätten sich gegenseitig beeinflusst.
**Resolution:** EC-02a erschöpft den Limiter selbst (Acquiren bis zur Ablehnung); UC-02 prüft die
Verfügbarkeit über `GetStatistics().CurrentAvailablePermits` (verbraucht kein Permit) und wartet notfalls
bis zum Rollen des 1-Minuten-Fensters. Beide Tests sind ausführungsunabhängig grün (90/90).

### 2026-11-25 — Testprojekt ohne `.csproj`

**Root cause:** `BlazorMAS.Tests/` existierte nur als Ordner mit `bin/`, `obj/`, `TestResults/` — ohne
Projektdatei und ohne Quellen; `BlazorMAS.slnx` enthielt nur das UI-Projekt. Ohne Testprojekt wäre kein
abgeleiteter Test ausführbar.
**Resolution:** Slice S00-setup (Wave 1) richtet das MSTest-Projekt ein (`net10.0`, nur
`Microsoft.*`/`MSTest.*`) und nimmt es in die Solution auf.

### 2026-11-25 — Kontext-Skript für Slice-Dateien fehlt

**Root cause:** `.github/scripts/Expand-SliceContext.ps1` existiert nicht (`.github/scripts/` ist leer),
Plan-Step 5c (Kontextblöcke in die Slice-Dateien einfügen) war nicht ausführbar.
**Resolution:** Als offener Punkt an den Orchestrator gemeldet; die `context:`-Zeilen waren gesetzt, die
Slice-Implementierungen wurden ohne eingefügten Kontextblock durchgeführt.
