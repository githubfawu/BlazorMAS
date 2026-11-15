---
type: runbook
plan_id: 20261107-weather-forecast
feature: Weather Forecast
status: complete
created: 2026-11-15
updated: 2026-11-15
tags: [feature, blazor, weather-forecast, location]
related: [README.md, decisions.md]
---

# Runbook — Weather Forecast

## Bootstrap Icons assets (R4-07 — HUMAN ACTION)

`BlazorMAS/wwwroot/lib/bootstrap-icons/` is missing (the plan noted only an empty `fonts/` folder at planning
time; verified 2026-11-15: the folder does not exist yet). Until the assets are copied, the cloud-cover icons
in `DailyForecastCard` will not render.

1. Copy `bootstrap-icons.min.css` into `BlazorMAS/wwwroot/lib/bootstrap-icons/`.
2. Copy `bootstrap-icons.woff2` and `bootstrap-icons.woff` into `BlazorMAS/wwwroot/lib/bootstrap-icons/fonts/`.
3. Source: official Bootstrap Icons release (MIT, no npm/NuGet).

Status: **open** as of 2026-11-15.
