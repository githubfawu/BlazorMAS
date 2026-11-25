## Security Review Report — alle Slices

**Plan:** 20261125-weather-forecast
**Slices:** S00-setup, S01-wx-model, S02-search-location, S03-load-forecast, S04-sun-advice, S05-forecast-display, S06-change-location
*(Hinweis: Die angegebenen Dateien `S05-weather-page.md` und `S06-cache-reload.md` gibt es nicht. Gescannt habe ich stattdessen `S05-forecast-display.md` und `S06-change-location.md`.)*
**Security-sensitive Slices:** S02 (Freitext des Nutzers wird Teil einer externen URL), S03 (ausgehender HTTPS-Aufruf mit Koordinaten), S05 (öffentliche Seite zeigt Ortsdaten an)
**Stack:** blazor
**Vollständig gelesen:** `Program.cs`, `Services/GeocodingService.cs`, `Services/LocationSearchService.cs`, `Services/OpenMeteoWeatherApi.cs`, `Services/WeatherForecastService.cs`, `Services/WeatherCache.cs`, `Weather/WeatherCondition.cs`, `Components/Pages/Weather.razor`, `Components/Weather/LocationSearch.razor`, `Components/Weather/ForecastDayCard.razor`, `Components/_Imports.razor`, `appsettings.json`
**Nur per Musterprüfung gescannt** (Secrets, `MarkupString`, JS-Interop, Raw-SQL, `Random`, CORS): `Weather/Location.cs`, `DailyWeather.cs`, `WeatherForecast.cs`, `SunProtectionAdvice.cs`, `WeatherServiceException.cs`, `Services/IGeocodingService.cs`, `IWeatherApi.cs`, `OpenMeteoResponse.cs`, die Tests und Fakes unter `BlazorMAS.Tests/`, `BlazorMAS.Tests.csproj`, `BlazorMAS.slnx`
**Datum:** 2026-11-25

**Zuordnung der Stufen:** 🔴 CRITICAL = Critical/High · 🟠 IMPORTANT = Medium · 🟡 SUGGESTION = Low

---

### Was bereits in Ordnung ist

- **Secrets:** keine im Code und keine in `appsettings.json`. Open-Meteo wird ohne Schlüssel genutzt.
- **SSRF und URL-Injection:**
  - Beide Hosts sind feste Konstanten im Code.
  - Der Suchbegriff wird mit `Uri.EscapeDataString` kodiert.
  - Koordinaten sind `double`-Werte und werden mit `CultureInfo.InvariantCulture` formatiert.
  - Ein Nutzer kann keinen Host und keinen Pfad steuern.
- **XSS:**
  - Alle Ausgaben laufen über das Razor-Encoding.
  - Es gibt kein `MarkupString`, keine Aufrufe über `IJSRuntime` und kein `NavigateTo` mit Nutzereingaben.
  - Der `onerror`-Handler in `ForecastDayCard` enthält nur eine Konstante.
- **Fehleranzeige:** Die UI zeigt feste Fehlertexte, nie `ex.Message`. `DetailedErrors` ist nicht aktiviert, und `UseExceptionHandler` greift außerhalb der Development-Umgebung.
- **HTTPS:** `UseHsts` und `UseHttpsRedirection` sind aktiv. Alle ausgehenden Aufrufe nutzen HTTPS. Die HttpClients haben ein Timeout von 10 Sekunden.
- **Antiforgery:** bleibt aktiv. Das Feature hat keine Formulare und kein CORS.
- **Logging:** Der Suchbegriff wird bewusst nicht geloggt. Log-Aufrufe nutzen Message-Templates statt String-Interpolation.
- **Kryptografie und Datenbank:** nicht betroffen. Es gibt keine Kryptografie, kein `Random` und keine SQLite-Datei (Entscheidung D1).
- **CDN-Version:** Die Version ist festgelegt (`@mdi/svg@7.4.47`), nicht `@latest`.

---

### 🔴 CRITICAL Issues (vor dem Merge beheben)

_Keine kritischen Befunde._

---

### 🟠 IMPORTANT Issues (im selben Sprint beheben)

| ID | Slice | Layer | File | Line | Category | Beschreibung | Vorgeschlagener Fix | OWASP |
|----|-------|-------|------|------|----------|-------------|---------------|-------|
| S01 | S01-wx-model / S05-forecast-display | ui | [BlazorMAS/Weather/WeatherCondition.cs](BlazorMAS/Weather/WeatherCondition.cs#L194), [ForecastDayCard.razor](BlazorMAS/Components/Weather/ForecastDayCard.razor#L19) | L194 / L19 | Third-Party-Abhängigkeit / Datenschutz | Der Browser jedes Besuchers lädt die Icons direkt von `cdn.jsdelivr.net`. Dabei gehen IP-Adresse und User-Agent ohne Einwilligung an einen Dritten. Das ist ein DSGVO-Risiko, vergleichbar mit dem Google-Fonts-Urteil des LG München. Außerdem hängt die Verfügbarkeit am CDN, und für `<img>` ist kein SRI möglich. | Die etwa 10 verwendeten SVGs (CC-BY 4.0) unter `wwwroot/img/weather/` selbst hosten und `BASE_URL` auf `/img/weather/` setzen. Die Attribution im Footer bleibt. | A03 (Supply Chain), Datenschutz |
| S02 | S02-search-location / S03-load-forecast | infrastructure | [BlazorMAS/Program.cs](BlazorMAS/Program.cs#L17) | L17, L23 | Insecure Design / DoS | Die Seite ist anonym erreichbar, und jeder Client kann beliebig viele ausgehende Aufrufe von der Server-IP an Open-Meteo auslösen. Der Debounce gilt nur pro Circuit, und Geocoding-Ergebnisse werden nicht gecacht. Mit vielen parallelen Circuits ist das kostenlose Kontingent (600 Aufrufe/min, 10.000/Tag pro IP) schnell erschöpft, und das Feature fällt für alle Nutzer aus. Die HTTP-Rate-Limiting-Middleware greift nicht für SignalR-Events. | Einen `DelegatingHandler` mit einem globalen `System.Threading.RateLimiting`-Limiter (Token Bucket) an beide benannten HttpClients hängen. Ist das Limit erreicht, eine `WeatherServiceException` werfen. Zusätzlich Geocoding-Ergebnisse kurz im `IMemoryCache` halten. | A06 (Insecure Design) |

---

### 🟡 SUGGESTIONS (zusätzliche Absicherung)

| ID | Slice | Layer | File | Line | Category | Beschreibung | Vorgeschlagener Fix | OWASP |
|----|-------|-------|------|------|----------|-------------|---------------|-------|
| S03 | S02-search-location | application / ui | [LocationSearchService.cs](BlazorMAS/Services/LocationSearchService.cs#L40), [LocationSearch.razor](BlazorMAS/Components/Weather/LocationSearch.razor#L13) | L40 / L13 | Input-Validierung | Es gibt eine Mindest-, aber keine Höchstlänge. Begrenzt wird die Eingabe nur durch die SignalR-Nachrichtengröße (32 KB), sodass sehr lange Abfragen an den externen Dienst gehen können. | `MAX_LENGTH = 100` einführen. Im Service längere Eingaben kürzen oder ablehnen, und im Eingabefeld `maxlength="100"` setzen. | A05 |
| S04 | S02 / S03 | infrastructure | [BlazorMAS/Program.cs](BlazorMAS/Program.cs#L17) | L17 | Logging / PII | Die HttpClientFactory loggt die Request-URI auf Level `Information`. Sie enthält den Suchbegriff (eventuell eine Heim-PLZ) und Koordinaten. Laut meinem Kenntnisstand schwärzt .NET 9 und neuer den Query-String standardmäßig. Im Projekt habe ich das nicht geprüft. | Prüfen, dass `System.Net.Http.DisableUriRedaction` nicht gesetzt ist. Optional `"System.Net.Http.HttpClient": "Warning"` in `appsettings.json` eintragen. | A09 |
| S05 | S06-change-location | application | [WeatherCache.cs](BlazorMAS/Services/WeatherCache.cs#L57) | ~L57 | Ressourcenverbrauch | Der `IMemoryCache` ist ein Singleton ohne `SizeLimit`. Jeder neue Ort bleibt 10 Minuten im Speicher, sodass der Speicher bei massenhafter Ortswahl unbegrenzt wächst. | Bei `AddMemoryCache` eine `SizeLimit` setzen (z. B. 1000) und jedem Eintrag `Size = 1` geben. | A06 |
| S06 | S03-load-forecast | application | [WeatherForecastService.cs](BlazorMAS/Services/WeatherForecastService.cs#L141) | ~L141 | Log-Injection | `ParseDate` übernimmt den unbekannten String aus der externen Antwort ungekürzt in die Exception-Message. Diese landet über `LogWarning(ex, …)` im Log und kann Zeilenumbrüche oder viel Text enthalten. | Den Wert nicht in die Message übernehmen, sondern nur den Index nennen, oder ihn auf z. B. 32 Zeichen kürzen und Zeilenumbrüche entfernen. | A09 |
| S07 | S05-forecast-display | ui | [ForecastDayCard.razor](BlazorMAS/Components/Weather/ForecastDayCard.razor#L20) | L20 | Misconfiguration (CSP) | Der Inline-Handler `onerror="…"` verhindert eine strikte Content-Security-Policy, weil er `'unsafe-inline'` erfordert. Aktuell ist gar keine CSP gesetzt. | Den Fallback in C# lösen: Blazor-Event `@onerror` mit einem Fallback-Flag. Mit Self-Hosting (S01) entfällt der Fallback weitgehend. Danach eine CSP einführen. | A02 |
| S08 | S02-search-location | infrastructure | [GeocodingService.cs](BlazorMAS/Services/GeocodingService.cs#L78) | ~L78 | Input-Validierung (externe Daten) | Breiten- und Längengrad aus der Geocoding-Antwort werden nicht auf ihren Wertebereich geprüft. Sie fließen in den Cache-Key und in die nächste URL. | `Latitude` auf −90 bis 90 und `Longitude` auf −180 bis 180 prüfen, sonst eine `WeatherServiceException` werfen. | A05 |
| S09 | S05-forecast-display | ui | [Weather.razor](BlazorMAS/Components/Pages/Weather.razor#L1) | L1 | Authorization (Doku) | Die Seite ist bewusst öffentlich, weil im Feature keine Authentifizierung geplant ist. Im Code steht dazu kein Hinweis, deshalb könnte sie bei einer späteren Einführung von Auth übersehen werden. | Einen einzeiligen Razor-Kommentar ergänzen: „öffentlich laut Anforderung, keine personenbezogenen Daten“. Sobald Auth kommt, `[AllowAnonymous]` explizit setzen. | A01 |
| S10 | — (nicht vom Feature geändert) | infrastructure | [appsettings.json](BlazorMAS/appsettings.json#L8) | L8 | Misconfiguration | `"AllowedHosts": "*"` (Standard aus dem Template) deaktiviert die Host-Header-Filterung. | In `appsettings.Production.json` die konkreten Hostnamen eintragen. | A02 |

---

### ℹ️ Full-Repo SAST+SCA

Dieser Review umfasst **nur die Dateien aus den Slice-Dateien** oben. Für einen vollständigen SAST-Scan mit CWE-IDs und eine Prüfung der Abhängigkeiten (SCA) über das ganze Repository:

```
@sast-sca-security-analyzer scan c:\dev\BlazorMAS
```

---

**Status: PENDING HUMAN APPROVAL**

Die Befunde S01 und S02 (🟠) öffnen das Security-Gate. S03–S10 (🟡) kommen auf die Liste der verschobenen Punkte.