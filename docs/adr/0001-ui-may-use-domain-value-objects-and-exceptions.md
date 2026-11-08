# 0001 — UI may use Domain value objects and exceptions read-only

- **Status:** accepted
- **Date:** 2026-11-08
- **Source:** orchestrator gate R1 (human answered "A")
- **Feature:** [20261107-weather-forecast](../features/20261107-weather-forecast/README.md)

## Context

Repository convention: the UI references Application (and Infrastructure for DI only), components call Application services via DI. The weather feature's Blazor components need the Location value object and the `WeatherProviderUnavailableException`. Review finding R1-01 flagged the UI importing `BlazorMAS.Domain.*` as a layer deviation.

## Decision

UI components may import `BlazorMAS.Domain.Locations` and `BlazorMAS.Domain.Exceptions` and use their types read-only (display, selection, exception handling). No Domain behaviour is invoked to mutate state from the UI. No Application-layer DTO or exception wrapper is introduced for these types.

## Alternatives considered

- `LocationDto` plus an Application-level exception type — rejected as duplicate types without added behaviour (plan decision S01-3).

## Consequences

- Fewer mapping types; UI is coupled to the shape of `Location` and `WeatherProviderUnavailableException`.
- Applies to this deviation only; other Domain types remain accessed through Application services.
