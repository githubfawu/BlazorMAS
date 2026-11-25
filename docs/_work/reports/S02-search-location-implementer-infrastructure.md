# S02-search-location — implementer (infrastructure)
plan_id: 20261125-weather-forecast | date: 2026-11-25 | mode: implement

✅ LAYER COMPLETE — S02-search-location / infrastructure
Files created: BlazorMAS/Services/GeocodingService.cs
Files changed: BlazorMAS/Program.cs (DI: AddHttpClient(nameof(GeocodingService), Timeout 10s) + AddScoped<IGeocodingService, GeocodingService>() + AddScoped<LocationSearchService>(), decision 4; bestehende Struktur unverändert ergänzt)
Migration needed: no
Build check: ✅ 0 errors after 1 builds (`dotnet build BlazorMAS/BlazorMAS.csproj`)
Assumptions: none
Blockers: none
Next: ui

## Umgesetzte Regeln
- Decision 3: URL exakt aus UC-01 Schritt 4 (`https://geocoding-api.open-meteo.com/v1/search?name={query}&count=10&language=de&format=json`, `count` über `LocationSearchService.MAX_RESULTS`); Query mit `Uri.EscapeDataString`; `results[]` via `System.Text.Json` (private Records mit `JsonPropertyName`) → `Location`; fehlende optionale Felder (`admin1`, `country`, `postal_code`) → `null`; leere/fehlende `results` → leere Liste, kein Werfen.
- Decision 5: `HttpRequestException` / `JsonException` → `WeatherServiceException`; Timeout der HttpClient (OperationCanceledException ohne externes ct) → `WeatherServiceException` (EC-02a); Abbruch des Aufrufenden (`cancellationToken.IsCancellationRequested`) wird weitergereicht.
- `// SECURITY: review required` am URL-Eintrittspunkt (einziger Ort, an dem Nutzereingabe die Klasse verlässt); Suchbegriff wird nie geloggt.
- IHttpClientFactory mit benanntem Client `nameof(GeocodingService)`; keine neuen Pakete (nur `System.Text.Json`).
- Annahme dokumentiert (nicht Assumption i. S. des Berichts): fehlen der Pflichtfelder `name`/`latitude`/`longitude` in einem Treffer gilt als ungültige Antwort → `WeatherServiceException` (Entscheidung 5), da `Location.Name/Latitude/Longitude` `required` sind.
