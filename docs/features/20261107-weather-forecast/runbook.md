---
type: runbook
plan_id: 20261107-weather-forecast
feature: Weather Forecast (Wetter-Seite)
status: complete
created: 2026-11-07
updated: 2026-11-07
tags: [feature, blazor]
related: [README.md, decisions.md, obstacles.md, plan.md]
---

# Runbook — Weather Forecast

Operational steps that differ from the repository defaults. No database, no migrations, no feature
flags, no background jobs — the feature has no persistence.

## Run

```
dotnet run --project BlazorMAS
```

Open the Weather page. The page starts without a Location; a Location is selected per request and never
stored. Outbound HTTPS access to the Open-Meteo Geocoding and Forecast APIs is required — without it
the page shows the German provider-unavailable error (EC-01c / EC-02a). No API key or secret is needed
and none is configured.

## Test

```
dotnet test --solution BlazorMAS.slnx --no-progress
```

`global.json` pins the Microsoft.Testing.Platform runner, so the VSTest-only flags
`--nologo` / `--logger "console;verbosity=minimal"` are rejected (exit code 5, "no tests executed") —
see [obstacles.md](./obstacles.md). Per-project runs: `dotnet test --project BlazorMAS.Domain.Tests --no-build --no-progress`.
Expected totals at Phase 5: 64 tests, 64 passed (see [README.md](./README.md)).

## Cache

Forecast responses are held in an in-process `IMemoryCache` for about 10 minutes per Location
(`CachingWeatherForecastProvider`, keyed on coordinates). Restarts clear it; there is nothing to
evict manually. Known limitations (no `SizeLimit`, key ignores time zone/place name) are listed under
[README.md → Open Points](./README.md).
