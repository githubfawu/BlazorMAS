---
type: decisions-log
plan_id: 20261125-weather-forecast
pbi: ""
feature: Wetter-Prognose auf der Weather-Seite
status: complete
created: 2026-11-25
updated: 2026-11-25
tags: [feature, blazor, weather-forecast, location, weather-condition, sun-protection-advice]
related: [README.md, architecture.md, obstacles.md, requirements.md, plan.md]
---

# Decisions — Wetter-Prognose

Ein Feature-scope-Eintrag pro Entscheidung/Gate, neueste zuerst. Gate-Texte sind wörtlich übernommen.

### 2026-11-25 — Phase 5: alle deferred Review-Punkte gefixt (source: orchestrator-gate)

**Context:** Nach R1/R2/R3 waren 8 + 1 + 11 deferred Punkte offen.
**Decision:** Alle deferred Punkte aus R1/R2/R3 wurden in Phase 5 gefixt. Ausnahmen: **R1-07**
(mixed return type `SymbolPath`) ist durch das Self-Hosting superseded; **R1-04** und **R2-08**
(Tests für `GeocodingService` / `OpenMeteoWeatherApi`) wurden **abgelehnt**.
**Rationale:** Repo-Konvention „hand-written fakes only, keine `HttpMessageHandler`-Stubs" für
Service-Tests; die Produktionspfade bleiben bewusst ungetestet (requirements.md: keine
HTTP-Integrationstests).

### 2026-11-25 — Security-Gate: beide Important-Befunde gefixt (source: human, security-reviewer)

**Context:** Security-Review scope=full: 0 critical / 2 important (S-01 CDN-DSGVO, S-02 Rate-Limiting),
S03–S10 (Low) deferred. Gate-Text des Menschen: „Beide fixen".
**Decision:** S-01: 11 MDI-SVGs self-hosted unter `wwwroot/img/weather/`, `WeatherIcons.BASE_URL =
"/img/weather/"`. S-02: `RateLimitedHandler` (`FixedWindowRateLimiter`, 500 Permits/1 min) an beiden
benannten HttpClients.
**Rationale:** S-01 vermeidet die Übertragung von IP/User-Agent an einen Dritten ohne Einwilligung
(DSGVO, vergleichbar Google-Fonts-Urteil); S-02 hält die eigene Aufrufrate unter dem Open-Meteo-
Freikontingent (~600/min pro IP) und verhindert Totalausfall für alle Nutzer.

### 2026-11-25 — B1 revidiert: Material Design Icons lokal self-hosted statt CDN (source: security-reviewer, human)

**Context:** Die Slice-Texte S01 und S05 (Decision 5) beschreiben noch `org/open-meteo/icons` bzw.
jsDelivr-CDN; mit B1 waren es MDI von `cdn.jsdelivr.net`. Beides ist nicht mehr der Ist-Zustand.
**Decision:** Symbole aus dem gepinnten npm-Paket `@mdi/svg@7.4.47` (CC-BY 4.0) werden heruntergeladen
und app-relativ aus `wwwroot/img/weather/` ausgeliefert; `BASE_URL = "/img/weather/"`.
`SymbolPath()` und der Fallback-Zweig (`wwwroot/img/weather-unknown.svg` + „unbekannt") sind unverändert.
**Rationale:** DSGVO (S-01), Unabhängigkeit von der CDN-Verfügbarkeit, kein unpinned `@latest` (R1-09).
Attribution (Open-Meteo, Material Design Icons, CC-BY 4.0) bleibt im UI-Footer.

### 2026-11-25 — Rate-Limiting: transienter Handler, statischer Limiter (source: reviewer, implementer)

**Context:** HTTP-Rate-Limiting-Middleware greift nicht für SignalR-Events; der Debounce gilt nur pro Circuit.
**Decision:** `DelegatingHandler` mit `System.Threading.RateLimiting.FixedWindowRateLimiter`
(PERMIT_LIMIT 500, WINDOW 1 min, QueueLimit 0) an den HttpClients `nameof(GeocodingService)` und
`nameof(OpenMeteoWeatherApi)`; ohne freies Permit sofort `WeatherServiceException` mit
„Zu viele Wetteranfragen. Bitte in einer Minute erneut versuchen."
**Rationale:** `IHttpClientFactory` verwirft wiederverwendete `DelegatingHandler` → Handler muss
`transient` sein, die Begrenzung liegt im statisch geteilten Limiter. Nicht-blockierendes
`AttemptAcquire`, damit ein überlasteter Dienst die UI nicht blockiert.

### 2026-11-25 — R3-Gate: S05 + S06 angenommen (source: human)

**Context:** Review R3 (S05-forecast-display, S06-change-location): 0 critical / 1 high.
**Decision:** Gate-Text des Menschen: „ok" → 11 deferred.
**Rationale:** Keine kritischen Befunde; UC-03/EC-02a testabgedeckt, bUnit-Komponententests sind
laut requirements.md bewusst nicht eingesetzt.

### 2026-11-25 — R2-Gate: „fix" (source: human)

**Context:** Review R2 (S03-load-forecast, S04-sun-advice): 0 critical / 5 high.
**Decision:** Gate-Text des Menschen: „fix" → R2-01..R2-05 (plus R2-09) gefixt, Delta-Prüfung ok;
R2-11 deferred (in Phase 5 als NaN-Test nachgeholt).
**Rationale:** R2-05 verschob die UV-Stufenzuordnung um eine Stufe gegenüber der WHO/EC-Klassifikation
aus UC-04 — Korrektur vor Annahme des Batches.

### 2026-11-25 — R1-Gate: „fix" + zwei Folgereparaturen bei den Icon-URLs (source: human)

**Context:** Review R1 (S00-setup, S01-wx-model, S02-search-location): 0 critical / 3 high.
**Decision:** Gate-Text des Menschen: „fix" → alle High gefixt; danach zwei Folgereparaturen:
doppelter `svg/`-Präfix (`.../svg/svg/…` → 404) und unpinned `@latest` → gepinnte npm-URL, per
HTTP 200 verifiziert. Delta-Prüfung ok, 8 deferred.
**Rationale:** Die verbliebenen Reste R1-12/R1-13 waren Teil derselben Fix-now-Items (R1-01/R1-02) →
ohne neues Gate behoben. Details in [Obstacles](./obstacles.md).

### 2026-11-25 — D1: alles im UI-Projekt, keine neuen Layer-Projekte (source: clarify, human)

**Context:** Ziel-Layout des Repos sieht `BlazorMAS.Domain`/`.Application`/`.Infrastructure` vor.
**Decision:** Das Feature bleibt component-lokal im UI-Projekt `BlazorMAS` (`Weather/`, `Services/`,
`Components/`); die Schichten sind Ordner, die Glossary-Begriffe bleiben die Namens-Norm.
**Rationale:** Bestehende Seite `/weather` wird nur um einen schmalen, DI-registrierten
Dienst-Zugriff erweitert; keine Persistenz, keine wiederverwendbare Domain — der Aufwand für drei
neue Projekte und deren Verdrahtung wäre größer als der Nutzen.
**Related ADR:** Vorschlag siehe Abschlussbericht des Documenter — noch nicht angelegt.

### 2026-11-25 — Kein Cache für Fehler, Key mit Namens-Präfix (source: planner)

**Context:** UC-03 verlangt Cache-Nutzung, EC-02a verlangt funktionierenden „Erneut versuchen".
**Decision:** `WeatherCache.GetOrLoadAsync` cacht nur erfolgreiche `WeatherForecast`; Key ist das
Tuple `(nameof(WeatherCache), location)`, `AbsoluteExpirationRelativeToNow = TTL` (10 min).
**Rationale:** Ein Fehlerzustand darf nicht 10 Minuten wirksam bleiben; der Präfix vermeidet Kollisionen
im gemeinsamen `IMemoryCache` (R3-11).

### 2026-11-25 — Plan 20261125-weather-forecast genehmigt (source: human)

**Context:** 4 Use Cases (UC-01..UC-04), 2 Edge Cases (EC-01a, EC-02a), 7 Slices in 4 Waves.
**Decision:** S00-setup → S01-wx-model → S02/S03/S04 → S05 → S06; Review-Batches R1 (S00–S02),
R2 (S03–S04), R3 (S05–S06); ein Sicherheits-Review über alle Slices.
**Rationale:** S00 ist Voraussetzung (das Testprojekt existierte ohne `.csproj`), keine zyklischen
Abhängigkeiten, alle Größenlimits eingehalten.
