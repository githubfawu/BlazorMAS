📄 DOCUMENTATION FINALIZED — 20261125-weather-forecast
Folder: docs/features/20261125-weather-forecast/
Files: README.md, architecture.md, decisions.md, obstacles.md, runbook.md
Archived: requirements.md, plan.md (moved from docs/_work/, stamped archived: true)
Tests: 90/90 passed (0 failed, 0 skipped) — eigener Lauf 2026-11-25, deckungsgleich mit
       docs/_work/reports/phase5-security-tests.md; Full-Build 0 errors / 0 warnings
Size budget: README 79 / architecture 110 / decisions 107 Zeilen — alle unter dem Budget,
             keine Konsolidierung nötig
Endstate-Korrekturen gegenüber älteren Slice-Texten dokumentiert:
  - Icons: MDI @mdi/svg@7.4.47 (CC-BY 4.0) self-hosted unter wwwroot/img/weather/,
    WeatherIcons.BASE_URL = "/img/weather/" (S01/S05-CDN-Texte ersetzt, B1→Self-Hosting nachgezeichnet)
  - RateLimitedHandler: 500 Permits/1 min, transienter Handler + statischer Limiter, an beiden benannten HttpClients
  - D1: alle Artefakte im UI-Projekt (Weather/, Services/, Components/), keine neuen Layer-Projekte
  - Keine DB/SQLite; Daten flüchtig im IMemoryCache (TTL 10 min, Key (nameof(WeatherCache), location))
  - Bekannte Punkte S03–S10 + abgelehnte R1-04/R2-08 im README-Abschnitt "Bekannte Punkte und Ausblick"
ADR: suggested 0001-feature-scope-without-layer-projects — awaiting confirmation

Hinweis: docs/README.md (Übersicht docs/_work, docs/features, docs/adr) existiert noch nicht —
bei Bedarf separat anlegen. Git-Operationen (Review/Commit) bleiben beim Menschen.
