---
type: requirements
plan_id: 20261125-weather-forecast
pbi: ""
feature: Wetter-Prognose auf der Weather-Seite
status: complete
created: 2026-11-25
updated: 2026-11-25
archived: true
archived_date: 2026-11-25
tags: [feature, blazor, weather-forecast, location, weather-condition, sun-protection-advice]
related: [README.md, architecture.md, plan.md]
---

# Requirements — Wetter-Prognose auf der Weather-Seite
plan_id: 20261125-weather-forecast
date: 2026-11-25
status: COMPLETE (Phase 1 / CLARIFIER — 4 Use Cases, 2 Edge Cases)

> Übernommene Vorgaben aus dem Repo-Kontext (nicht erneut gefragt):
> - Bestehende Seite `BlazorMAS/Components/Pages/Weather.razor` wird erweitert (aktuell Zufallsdaten, `StreamRendering`).
> - Entscheidung D1: Feature bleibt component-lokal im UI-Projekt `BlazorMAS` — keine neuen
>   Domain/Application/Infrastructure-Projekte, solange nicht nötig.
> - NuGet-Policy: `Microsoft.*`/`System.*`/`MSTest.*`/`bunit` frei; andere Pakete nur mit Begründung.
>   Externe Bilddatenquellen/Symbol-Bibliotheken sind vom Nutzer ausdrücklich erlaubt.
> - Testprojekt `BlazorMAS.Tests` (MSTest + bUnit) ist vorhanden.

## DDD Glossary (Ubiquitous Language)

| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Location | Vom Nutzer über die Suche gewählter Ort mit Name, Region/Land, Postleitzahl (falls vorhanden) und Breite/Länge; identifiziert eindeutig den Wetterabruf | Value Object |
| WeatherForecast | Aggregat für einen Location: der aktuelle Tag plus die nächsten 4 Tage (5 Tage gesamt) | Aggregate Root |
| DailyWeather | Wetterdaten eines einzelnen Tages: Datum, Min-/Max-Temperatur in °C, Bewölkungsgrad, Wind- und Böenspitze des Tages, UV-Index | Entity |
| WeatherCondition | Bewölkungsgrad, abgebildet als WMO-Wetter-Code aus Open-Meteo mit Mapping auf Bild/Symbol und Text | Enum (Value Object) |
| SunProtectionAdvice | Aus dem UV-Index abgeleitete Empfehlung zur Sonnencreme-Nutzung (Stufe + Text) | Value Object |
| WeatherServiceException | Fehlerzustand bei der Wetter-/Geocoding-Beschaffung (Ort nicht gefunden, API nicht erreichbar, ungültige Eingabe) | Domain Exception |

> Hinweis zu D1: Alle Typen werden im UI-Projekt `BlazorMAS` angelegt (keine neuen
> Domain/Application/Infrastructure-Projekte). Die Begriffe sind trotzdem die
> Namens-Norm für Code und Tests.

## Use Cases

### UC-01: SearchLocation
- **Actor:** Anonymous User (Besucher der `/weather`-Seite)
- **Precondition:** Weather-Seite ist geöffnet, Suchfeld ist fokussierbar
- **Steps:**
  1. Benutzer tippt einen Ortsnamen oder eine Postleitzahl (alle Länder) in das Suchfeld.
  2. System ignoriert Eingaben, die nach `Trim()` kürzer als 2 Zeichen sind, und sendet keine Anfrage.
  3. System wartet 300 ms Eingabepause (Debounce) und bricht laufende Suchen bei neuer Eingabe ab.
  4. System ruft `https://geocoding-api.open-meteo.com/v1/search?name={query}&count=10&language=de&format=json` auf.
  5. System zeigt maximal 10 Vorschläge als Dropdown (Name, Region, Land, Postleitzahl falls vorhanden).
  6. Benutzer wählt einen Vorschlag per Klick oder Pfeiltasten + Enter.
- **Success:** Eine Liste passender `Location`-Vorschläge wird angezeigt; der ausgewählte `Location` liegt als Auswahl vor.
- **Test derivation:**
  - HAPPY PATH → `Location_UC01_SearchLocation_WithValidName_ReturnsCandidateList`
  - EC-01a: Eingabe zu kurz/leer → `Location_EC01a_WhenQueryTooShort_GeocodingFakeIsNotCalled`
  > Tests gegen eine handgeschriebene Fake-Implementierung der Geocoding-Dienstschnittstelle
  > (kein HTTP, kein bUnit) — siehe Technical Constraints → Tests.

### UC-02: LoadWeatherForecast
- **Actor:** Anonymous User
- **Precondition:** Ein `Location` wurde aus der Vorschlagsliste ausgewählt
- **Steps:**
  1. System baut die Open-Meteo-Anfrage für Breite/Länge des `Location`: `current=temperature_2m,weather_code,wind_speed_10m`, `daily=weather_code,temperature_2m_max,temperature_2m_min,wind_speed_10m_max,wind_gusts_10m_max,uv_index_max`, `forecast_days=5`, `timezone=auto`, `wind_speed_unit=kmh`.
  2. System mappt die JSON-Antwort auf `WeatherForecast` mit fünf `DailyWeather`-Einträgen (heute + 4 Folgetage) und `WeatherCondition` (WMO-Code → Symbol/Text).
  3. Für den heutigen Tag wird zusätzlich die aktuelle Temperatur ("jetzt") übernommen.
  4. System leitet pro Tag einen `SunProtectionAdvice` aus `uv_index_max` ab.
  5. System legt das Ergebnis für 10 Minuten im In-Memory-Cache ab (Schlüssel: `Location`).
  6. System rendert die 5 Tageskarten mit Temperatur, Bild/Symbol des Bewölkungsgrads, Wind- und Böenspitze, UV-Index und Sonnencreme-Empfehlung.
- **Success:** Die aktuellen Temperaturen in °C und die nächsten 4 Tage in gleicher Form sind sichtbar; der Cache enthält den `WeatherForecast`.
- **Test derivation:**
  - HAPPY PATH → `WeatherForecast_UC02_LoadWeatherForecast_WithValidLocation_ReturnsFiveDays`
  - EC-02a: API nicht erreichbar/Timeout → `WeatherForecast_EC02a_WhenApiFails_ThrowsWeatherServiceException`
  - MAPPING → `WeatherForecast_UC02_MapApiResponse_WithOpenMeteoPayload_ReturnsDailyWeatherValues`
  > Der Wetterabruf liegt hinter einer schmalen Dienstschnittstelle; Tests injizieren einen
  > handgeschriebenen Fake mit vorgegebenem Payload (kein `HttpMessageHandler`, kein bUnit).

### UC-03: ChangeLocation
- **Actor:** Anonymous User
- **Precondition:** Es werden bereits Wetterdaten für einen `Location` angezeigt
- **Steps:**
  1. Benutzer sucht und wählt einen anderen `Location`.
  2. System prüft den In-Memory-Cache (10 min Gültigkeit) für den neuen `Location`.
  3. Bei Cache-Treffer verwendet System die gespeicherten Daten, sonst lädt es gemäß UC-02 neu.
  4. System ersetzt die Anzeige vollständig durch die Daten des neuen `Location`.
- **Success:** Ausschließlich die Wetterdaten des neuen `Location` werden angezeigt; alte Daten des vorherigen Ortes sind entfernt.
- **Test derivation:**
  - HAPPY PATH → `WeatherForecast_UC03_ChangeLocation_LoadsNewLocationForecast`
  - CACHE HIT → `WeatherForecast_UC03_ChangeLocation_WithCachedLocation_SkipsApiCall`

### UC-04: DeriveSunProtectionAdvice
- **Actor:** System (abgeleitet aus `DailyWeather.UvIndexMax`)
- **Precondition:** Ein `DailyWeather` mit UV-Index-Wert liegt vor
- **Steps:**
  1. System klassifiziert den maximalen UV-Index des Tages.
  2. System erzeugt `SunProtectionAdvice` mit Stufe und deutschem Hinweistext.
  3. System rendert die Empfehlung neben dem UV-Index der Tageskarte.
- **Success:** Jeder angezeigte Tag hat eine zum UV-Index passende Sonnencreme-Empfehlung.
- **Klassifikation (Fixed-Level, WHO/EC):** 0–2 niedrig → "keine Sonnencreme nötig"; 3–5 mittel → "SPF 30, tagsüber eincremen"; 6–7 hoch → "SPF 30+, Mittagssonne meiden"; 8–10 sehr hoch → "SPF 50+, Hut & Schatten"; 11+ extrem → "SPF 50+ zwingend, pralle Sonne meiden".
- **Test derivation:**
  - HAPPY PATH → `SunProtectionAdvice_UC04_Derive_WithUvIndex5_ReturnsMediumAdvice`
  - BOUNDARY → `SunProtectionAdvice_UC04_Derive_WithUvIndexBoundary_ReturnsExpectedLevel`

## Edge Cases

| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01a | UC-01 | Sucheingabe nach Trim < 2 Zeichen oder nur Leerzeichen | Keine Geocoding-Anfrage; Hinweistext "Bitte mindestens 2 Zeichen eingeben"; Vorschlagsliste wird geleert |
| EC-02a | UC-02 / UC-03 | HTTP-Fehler, Timeout (10 s) oder ungültige Antwort der Open-Meteo-API | `WeatherServiceException`; Fehlermeldung mit "Erneut versuchen"-Button auf der Seite; Seite bricht nicht ab, bisher angezeigte Daten bleiben erhalten |

**Nicht als EC-* spezifiziert (behandelt, aber ohne eigene EC-ID und ohne Test):**
"Ort nicht gefunden" (Hinweistext, alte Daten bleiben), fehlende UV-Daten ("k/A" statt Empfehlung),
unbekannter `weather_code` (neutrales Symbol + "unbekannt"), Ladezustand (einfaches "Loading…").

## Security-Sensitive Use Cases

| Use Case | Reason | Review Required |
|----------|--------|-----------------|
| UC-01: SearchLocation | Nutzerseitige Freitexteingabe wird in eine externe URL übernommen → URL-Encoding/Validierung gegen Injection, keine Weitergabe personenbezogener Daten | ✅ After slice implementation |
| UC-02: LoadWeatherForecast | Ausgehender HTTPS-Aufruf an einen externen Dienst (Open-Meteo) mit vom Nutzer gewählten Koordinaten | ✅ After slice implementation |

Keine Authentifizierung/Authorization: `/weather` bleibt wie bisher anonym erreichbar.

## Technical Constraints

- **Hosting:** lokal / beliebiger Web-Host; ausgehende HTTPS-Requests an `open-meteo.com` sind direkt möglich (kein Proxy, kein Allow-Listing nötig).
- **Authentication:** keine — Seite bleibt anonym erreichbar.
- **Datenquellen:** Open-Meteo Forecast API (`https://api.open-meteo.com/v1/forecast`) und Open-Meteo Geocoding API (`https://geocoding-api.open-meteo.com/v1/search`). Kein API-Key, keine Credentials, keine Änderungen an `appsettings.json`.
- **Architektur (D1):** keine neuen Layer-Projekte. Implementierung im UI-Projekt `BlazorMAS`:
  `Components/Pages/Weather.razor` wird erweitert; Wetter-/Geocoding-Zugriff über schmale, per DI
  registrierte Dienste im UI-Projekt (z. B. `Services/WeatherService.cs`, `Services/GeocodingService.cs`)
  mit `IHttpClientFactory` (`AddHttpClient`, `Microsoft.*` — policy-konform).
- **HTTP:** `HttpClient` via `IHttpClientFactory`, Timeout 10 s, `System.Text.Json` für die Deserialisierung.
- **Symbole/Bilder:** `org/open-meteo/icons` (offene SVG-Wetterikonen) via CDN (jsDelivr/unpkg),
  Mapping von WMO-Code → Symbol; Fallback: neutrales lokales Symbol + Text "unbekannt".
- **Cache:** prozessinterner In-Memory-Cache (z. B. `MemoryCache` aus `Microsoft.Extensions.Caching.Memory`),
  Gültigkeit 10 Minuten pro `Location`. Kein Persistieren über Reload, kein localStorage.
- **Einheiten:** Temperatur in °C, Wind/Böen in km/h, UV-Index dimensionslos. Zeitzonen: `timezone=auto`
  (Datum/Tage der API-Antwort folgen der Ortszeit des gewählten Ortes).
- **Sprache der UI-Texte:** Deutsch; Geocoding mit `language=de`.
- **Attribution:** sichtbarer Quellenhinweis auf Open-Meteo (Daten) und die genutzten Icons im UI
  (Lizenzbedingung) — Teil des Scopes.
- **Performance:** kein messbares Ziel vereinbart; Umsetzung bleibt aber bei max. einem Geocoding-Request
  pro Debounce-Fenster und einem Wetter-Request pro Ortswechsel (Cache ausgenommen).
- **Compliance:** keine besonderen Anforderungen (keine personenbezogenen Daten, kein Tracking, keine Cookies).
- **Tests:** `BlazorMAS.Tests` (MSTest). Umfang: reine Mapping-/Logik-Tests ohne HTTP —
  WMO-Code→`WeatherCondition`, UV-Index→`SunProtectionAdvice` (inkl. Grenzen 2/3/5/6/7/8/10/11),
  JSON-Antwort→`WeatherForecast` über einen handgeschriebenen Fake hinter der Dienstschnittstelle,
  sowie Cache-/Ortswechsel-Logik. Keine `HttpMessageHandler`-Tests, keine bUnit-Komponententests.
- **Such-Interaktion:** Debounce 300 ms, Abbruch laufender Suchen bei neuer Eingabe (`CancellationToken`),
  mindestens 2 Zeichen, maximal 10 Vorschläge.

## Out of Scope

- **Keine Detail-/Minutenwerte:** kein Stundenverlauf, keine Diagramme/Kurven, keine Regenwahrscheinlichkeit,
  kein Niederschlag, keine Luftfeuchte, keine gefühlte Temperatur, keine Sonnenauf-/untergangswerte.
- **Keine längeren Zeiträume:** genau 5 Tage (heute + 4 Folgetage); keine 7-/16-Tage-Prognose,
  keine historischen Wetterdaten.
- **Keine Benutzerdaten:** keine Benutzerverwaltung, keine Favoriten oder gespeicherten Orte,
  keine Vergleichsansicht mehrerer Orte.
- **Keine automatische Standorterkennung:** die Browser-Geolocation-API wird nicht verwendet;
  der Ort wird ausschließlich über die Suche gewählt.
- **Keine Umschalter:** Einheiten sind fix (°C, km/h), UI-Sprache ist Deutsch; kein Einheiten-
  oder Sprachumschalter, kein Dark-Mode/Theme.
- **Kein Auto-Refresh:** keine Echtzeit-Aktualisierung (kein SignalR/Timer); Daten werden nur bei
  Ortswechsel oder über "Erneut versuchen" neu geladen.
- **Keine neuen Layer-Projekte:** `BlazorMAS.Domain`/`BlazorMAS.Application`/`BlazorMAS.Infrastructure`
  entstehen für dieses Feature nicht (Entscheidung D1).
- **Keine bUnit-Komponententests und keine HTTP-Integrationstests** (siehe Test-Strategie oben).
- **Kein Persistieren des gewählten Ortes** über einen Seiten-Reload hinaus.
