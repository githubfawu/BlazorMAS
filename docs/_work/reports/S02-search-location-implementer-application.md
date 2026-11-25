# S02-search-location — implementer / application

✅ LAYER COMPLETE — S02-search-location / application
Files created: BlazorMAS/Services/IGeocodingService.cs, BlazorMAS/Services/LocationSearchService.cs
Files changed: none
Migration needed: no
Build check: ✅ 0 errors after 2 builds (`dotnet build BlazorMAS/BlazorMAS.csproj`, exit code 0)
Assumptions: none
Blockers: none
Next: infrastructure

## Umsetzung (Decisions 1–2, UC-01, EC-01a)

- `IGeocodingService` — exakt das Skeleton-Signatur: `Task<IReadOnlyList<Location>> SearchAsync(string query, CancellationToken cancellationToken)`; XML-Doc verweist auf EC-02a-Muster (Entscheidung 5, Auslösung in Infrastructure).
- `LocationSearchService` (`sealed`, Consts `MIN_LENGTH = 2`, `MAX_RESULTS = 10` wie im Skeleton):
  - `SearchAsync(string? input, CancellationToken ct)`: `input?.Trim() ?? string.Empty`; bei `Length < MIN_LENGTH` → statische leere Liste `EmptyResults`, **kein** Aufruf von `IGeocodingService` (EC-01a; Test `Location_EC01a_WhenQueryTooShort_GeocodingFakeIsNotCalled` ist damit erfüllbar).
  - Sonst `_geocoding.SearchAsync(query, ct)` und `Take(MAX_RESULTS)` (UC-01 Schritt 5); `CancellationToken` wird durchgereicht (UC-01 Schritt 3).
  - `ArgumentNullException.ThrowIfNull(geocoding)` im Konstruktor; Benutzereingabe wird nicht geloggt.
  - `// SECURITY: review required` an der Stelle, an der der Freitext den Anwendungskern verlässt (Slice ist security-sensitive; URL-Encoding passiert in `GeocodingService`, Entscheidung 3).
- Verwendete reale Typen aus S01 unverändert: `BlazorMAS.Weather.Location` (record, `required Name/Latitude/Longitude`), `BlazorMAS.Weather.WeatherServiceException`.
- DI (Entscheidung 4: `AddHttpClient` + `AddScoped<IGeocodingService, GeocodingService>` + `AddScoped<LocationSearchService>()`) liegt laut Slice-Datei bei der Infrastructure-Schicht in `Program.cs` — hier nicht geändert.

## Hinweise für die nächsten Schichten

- Tests (S02/tests): Fake implementiert nur `IGeocodingService`; die leere Liste bei zu kurzer Eingabe ist dieselbe Instanz (`EmptyResults`) — für Identitätsvergleiche nicht auswerten, nur `Count`.
- UI: Der Hinweistext "Bitte mindestens 2 Zeichen eingeben" gehört in `LocationSearch.razor` und leitet sich aus `LocationSearchService.MIN_LENGTH` ab (Entscheidung 2).
