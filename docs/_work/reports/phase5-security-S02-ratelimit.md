# Phase 5 Security-Fix — Globaler Rate-Limiter auf Open-Meteo-Aufrufe

- `plan_id`: 20261125-weather-forecast
- `slice_id`: S03-load-forecast (Security-Fix aus S02-Review, nutzerfreigegeben)
- Layer: infrastructure (UI-Projekt `BlazorMAS`, da die HTTP-Infrastruktur dort liegt)
- Datum: 2026-11-25
- Findings-Grund: OWASP A06 / Insecure Design + DoS — Wetterseite anonym erreichbar,
  unbegrenzte ausgehende Aufrufe pro Circuit gegen `api.open-meteo.com` /
  `geocoding-api.open-meteo.com` (Freikontingent ~600 Calls/min pro Server-IP).

## Dateien

Neu:

- `BlazorMAS/Services/RateLimitedHandler.cs` — `sealed class RateLimitedHandler : DelegatingHandler`
  - `public static readonly FixedWindowRateLimiter Limiter` (prozessweit, eine Instanz über alle
    HttpClient-Instanzen der Factory), `PermitLimit = 500`, `Window = 1 Minute`, `QueueLimit = 0`.
  - `public const int PERMIT_LIMIT = 500`, `public static readonly TimeSpan WINDOW`,
    `public const string REJECTED_MESSAGE = "Zu viele Wetteranfragen. Bitte in einer Minute erneut versuchen."`
  - `SendAsync`: `Limiter.AttemptAcquire()` → ohne Permit sofort
    `throw new WeatherServiceException(REJECTED_MESSAGE)`; die Anfrage geht dann **nicht** ins Netz.
  - XML-Doc mit Kontingent-Begründung, `// SECURITY: review required` am Acquire.

Geändert:

- `BlazorMAS/Program.cs`
  - `builder.Services.AddTransient<RateLimitedHandler>();`
  - `AddHttpMessageHandler(sp => sp.GetRequiredService<RateLimitedHandler>())` an **beide**
    benannten Clients (`nameof(GeocodingService)` und `nameof(OpenMeteoWeatherApi)`).
  - `app.Lifetime.ApplicationStopping.Register(RateLimitedHandler.Limiter.Dispose);` —
    der statische Limiter wird von DI nicht erfasst, also beim Host-Shutdown entsorgt.

Unverändert (Prüfschritt 4, keine Anpassung nötig):

- `GeocodingService.SearchAsync`, `OpenMeteoWeatherApi.GetAsync`, `WeatherForecastService.FetchAsync`:
  alle Catch-Filter sind positiv (`ex is HttpRequestException or JsonException` bzw.
  `OperationCanceledException`) — eine `WeatherServiceException` aus dem Handler wird nicht
  eingefangen und erreicht die UI unverändert. `LocationSearchService` und `WeatherCache`
  fangen gar nichts.
- `Components/Pages/Weather.razor` / `Components/Weather/LocationSearch.razor`: fangen
  `WeatherServiceException` bereits und zeigen nach R3-05/R1-08 einen festen Hinweistext;
  der Ablehnungstext landet im Log (`Logger.LogWarning(ex, …)`), nicht in der UI.

## Build

`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q` → **0 Warnungen, 0 Fehler** (1 Build).

## Abweichung von der befohlenen Registrierung (wichtig)

Auftrag sah `AddSingleton<RateLimitedHandler>()` vor. Das ist mit `IHttpClientFactory`
nicht möglich: ein `DelegatingHandler` wird pro Pipeline (benannter Client ×
Handler-Lifetime) aufgebaut und die Factory lehnt eine wiederverwendete Instanz ab.
Empirisch verifiziert (net10.0, `Microsoft.NET.Sdk.Web`, `SetHandlerLifetime(2s)`):

```
a#1: OK
b#1: InvalidOperationException: The 'InnerHandler' property must be null.
     'DelegatingHandler' instances provided to 'HttpMessageHandlerBuilder' must not
     be reused or cached.
```

Deshalb: **Handler transient**, **Limiter statisch/Singleton**. Die Begrenzung sitzt im
Limiter, nicht im Handler — die Single-Instance-Anforderung ist damit erfüllt.
Gegentest mit transientem Handler: 3 verschiedene Handler-Instanzen über beide Clients und
über ein Handler-Lifetime-Ablaufen hinweg, der Zählerstand des Limiters war trotzdem
fortlaufend (`calls=1..4`), und die 4. Anfrage wurde abgelehnt.

Zusätzlich verifiziert: eine vom Handler geworfene eigene Exception wird von `HttpClient`
**nicht** umverpackt (kein `HttpRequestException`) — Typ und deutscher Text kommen unverändert
beim Aufrufer an.

## API-Hinweis

`System.Threading.RateLimiting` bietet **kein** nicht-blockierendes `TryEnterAllAsync`/
`TryAcquireAsync`. Die sofort entscheidende Variante ist `RateLimiter.AttemptAcquire(int)`
(wartet nie, gibt einen `RateLimitLease` zurück; Prüfung über `lease.IsAcquired`).
Der Namespace ist im geteilten Framework `Microsoft.AspNetCore.App` enthalten —
**kein neues NuGet-Paket**.

## Hinweise für unit-tester

1. Der Limiter ist `public static readonly` → **globaler Zustand über den ganzen Testlauf**.
   Tests sollten den Handler direkt mit einer eigenen `DelegatingHandler`-Kette testen
   (`new RateLimitedHandler { InnerHandler = new FakeHandler() }` + `HttpClient(handler)`),
   nicht über `IHttpClientFactory`.
2. Kontingent erschöpfen, ohne 500-mal durch den Handler zu gehen:
   `using var lease = RateLimitedHandler.Limiter.AttemptAcquire();` in einer Schleife, bis
   `!lease.IsAcquired`; danach erwarten: `WeatherServiceException` mit
   `RateLimitedHandler.REJECTED_MESSAGE`, **und** dass der Fake-`InnerHandler` nicht aufgerufen wurde.
   Danach ist das Fenster für alle folgenden Tests in dieser Minute verbraucht — Testreihenfolge
   bzw. `GetStatistics()`-Vorher/Nachher-Vergleich statt absoluter Zahlen verwenden, oder
   den erschöpfenden Test als einzigen in seiner Klasse führen.
3. Erwartete Ausnahmen pro Pfad:
   - Limiter voll → `WeatherServiceException` (kein `HttpRequestException`-Wrapping, kein Warten).
   - `cancellationToken` abgebrochen → `OperationCanceledException` (Handler fängt nichts).
4. Geplante Testnamen sollten die beiden Clients abdecken: identisches Verhalten für
   `nameof(GeocodingService)` und `nameof(OpenMeteoWeatherApi)` — ein gemeinsamer
   Handler-Test genügt, plus ein DI-Test, dass beide benannten Clients den Handler in der
   Pipeline haben (z. B. über `IHttpClientFactory` + Counting-Handler, oder als
   bUnit/Integrationsschnitt).
5. UI-Seite: `Weather.razor` zeigt weiterhin den festen Text
   "Wetterdaten konnten nicht geladen werden. Bitte erneut versuchen." — der
   Rate-Limit-Text ist nur im Log sichtbar. Falls der Nutzer den konkreten Hinweis sehen soll,
   ist das eine separate UI-Entscheidung (R3-05), hier nicht umgesetzt.

## Hinweise für reviewer

- `PERMIT_LIMIT = 500` ist eine bewusste Konstante unter dem Anbieterkontingent; kein Config-Key
  (KISS). Bei Bedarf später über `appsettings.json` konfigurierbar machen — dann muss der Limiter
  aus der statischen Feld-Initialisierung heraus und als DI-Singleton mit `Configure<...>` gebaut werden.
- Der Limiter ist pro **Prozess**, nicht pro Server-IP-Verbund: bei mehreren Instanzen
  (Load Balancing) addiert sich die Rate → `PERMIT_LIMIT` pro Instanz wählen.
- Kein Retry, kein Queueing (`QueueLimit = 0`) — bewusste Sofort-Ablehnung laut Auftrag.
