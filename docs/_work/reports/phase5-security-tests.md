# Phase 5 — Security-Tests: RateLimitedHandler (unit-tester-blazor)

plan_id: 20261125-weather-forecast
Date: 2026-11-25
Scope: Testschicht (`BlazorMAS.Tests/`) — neue Tests für `BlazorMAS/Services/RateLimitedHandler.cs` (S02, EC-02a / UC-02). Kein Produktivcode geändert.

## Test matrix

| ID | Klasse | Szenario | Erwartung | Testname |
|----|--------|----------|-----------|----------|
| EC-02a | RateLimitedHandler | Limiter erschöpft | `WeatherServiceException`, innerer Handler nicht aufgerufen | `RateLimitedHandler_EC02a_WhenLimiterExhausted_ThrowsWeatherServiceExceptionWithoutInnerCall` |
| UC-02 | RateLimitedHandler | Permit verfügbar | Anfrage genau einmal durchgereicht, Antwort zurückgegeben | `RateLimitedHandler_UC02_WhenPermitAvailable_CallsInnerHandlerAndReturnsResponse` |

## Changes

| # | Datei | Änderung |
|---|-------|----------|
| 1 | `BlazorMAS.Tests/Services/RateLimitedHandlerTests.cs` | Neue MSTest-Klasse mit den zwei Tests oben. Double: hand-geschriebener `CountingInnerHandler : HttpMessageHandler` (zählt Durchreichungen, antwortet statisch 200/"pong") — kein Netzwerk, kein Mock-Framework. Pipeline über `HttpMessageInvoker` auf den `DelegatingHandler`. |

## Design des statischen Limiters (testlauf-global)

`RateLimitedHandler.Limiter` ist eine statische `FixedWindowRateLimiter`-Instanz (PERMIT_LIMIT=500/min, QueueLimit=0). Wichtige Eigenschaft, aus der Klasse verifiziert: ein `FixedWindowRateLimiter` gibt verbrauchte Permits beim `Dispose` eines Leases **nicht** zurück — sie werden erst mit dem Rollen des Fensters neu aufgefüllt. Deshalb:

- **EC-02a** erschöpft den Limiter selbst (Acquiren bis zur Ablehnung), unabhängig vom Vorzustand. Assertion: `WeatherServiceException` mit `REJECTED_MESSAGE`, `_inner.CallCount == 0`.
- **UC-02** prüft die Verfügbarkeit über `Limiter.GetStatistics().CurrentAvailablePermits` (verbraucht kein Permit) und wartet notfalls bis zu 65 s auf das Rollen des 1-Minuten-Fensters. Assertion: `CallCount == 1`, `HttpStatusCode.OK`, Body `"pong"`.

Beide Tests sind damit unabhängig von der Ausführungsreihenfolge grün.

## Vollständige Regression

```
dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj --nologo -v q --logger "console;verbosity=minimal"
```

Ergebnis (TRX-Auswertung): `total=90 passed=90 failed=0 skipped=0`.

Erwartet 88 + 2 neue = 90 — erfüllt. 0 Iterationen zur Fehlerbehebung nötig (nur Compile-Fixes: `GetStatistics()`-Nullability, ungültiger `HttpMessageInvoker`-Parameter).

## Results

✅ TESTS COMPLETE — phase5 (security: RateLimitedHandler)

Results: 90/90 passed  |  0 failed  |  0 skipped
Ready for reviewer-blazor.
