---
type: adr
plan_id: 20261107-weather-forecast
status: accepted
updated: 2026-11-09
tags: [Location, LocationQuery, WeatherProviderUnavailableException]
related: []
---

# 0001 — UI may use Domain value objects and exceptions directly

## Context
Code review R1-02 (batch R1: S00–S02) found that the Blazor UI imports `BlazorMAS.Domain.Locations` (`_Imports.razor`) and `BlazorMAS.Domain.Exceptions` (`LocationSearch.razor`). The generic layer rule says the UI references Application only. The plan prescribes this usage (S01 decision 3: "no DTOs"; S02 `_Imports.razor` change).

## Decision
Immutable Domain value objects (`Location`) and domain exceptions (`WeatherProviderUnavailableException`) may be used directly by UI components. No Application DTOs or Application-level exceptions are introduced for the weather feature. The UI still never references Infrastructure types (DI composition only) and never mutates Domain state.

Accepted by the human at review gate R1 on 2026-11-09 ("Fix R1-01 and R1-02", approach: ADR route).

## Consequences
- Fewer mapping classes (KISS); later slices (S05 `WeatherForecast`, S08) may render Domain types the same way.
- The UI is coupled to Domain type shapes; a change to `Location` can require UI changes.
- Revisit with DTOs if a Domain type gains behaviour or data the UI must not see.
