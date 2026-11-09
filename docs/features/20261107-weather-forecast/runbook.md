---
type: runbook
plan_id: 20261107-weather-forecast
pbi: ""
feature: Weather Forecast (Wetter-Seite)
status: complete
created: 2026-11-09
updated: 2026-11-09
tags: [feature, blazor]
related: [README.md, architecture.md]
---

# Runbook — Weather Forecast (Wetter-Seite)

## Bootstrap Icons assets (manual copy)

`BlazorMAS/wwwroot/lib/bootstrap-icons/` contains only an empty `fonts/` folder. Until the assets
are copied, the `CloudCoverLevel` icons on the day cards do not render (open point R4-01).

1. Download the official Bootstrap Icons release (MIT license, no npm/NuGet).
2. Copy `bootstrap-icons.min.css` into `BlazorMAS/wwwroot/lib/bootstrap-icons/`.
3. Copy `bootstrap-icons.woff2` and `bootstrap-icons.woff` into `BlazorMAS/wwwroot/lib/bootstrap-icons/fonts/`.
4. Rebuild and reload the Weather page — icons render.

## Run locally

```
dotnet run --project BlazorMAS
```
