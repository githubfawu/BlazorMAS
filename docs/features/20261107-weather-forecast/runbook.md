---
type: runbook
plan_id: 20261107-weather-forecast
feature: Weather Forecast
status: active
created: 2026-11-08
updated: 2026-11-08
tags: [feature, blazor, weather]
related: [README.md, plan.md]
---

# Runbook — Weather Forecast

## Install Bootstrap Icons (manual, required for icons)

`BlazorMAS/wwwroot/lib/bootstrap-icons/` lacks `bootstrap-icons.min.css` and the fonts (S08 decision 7). The stylesheet link in `BlazorMAS/Components/App.razor` already exists and returns 404 until the files are present; icons do not render meanwhile.

1. Download the official Bootstrap Icons release (MIT; no npm/NuGet package).
2. Copy `bootstrap-icons.min.css` into `BlazorMAS/wwwroot/lib/bootstrap-icons/`.
3. Copy `bootstrap-icons.woff2` and `bootstrap-icons.woff` into `BlazorMAS/wwwroot/lib/bootstrap-icons/fonts/`.

## Run and test

- Run: `dotnet run --project BlazorMAS`
- Test: `dotnet test --project <test-project>.csproj` per test project (`global.json` selects Microsoft.Testing.Platform; `--nologo` and `-v` are not supported).
