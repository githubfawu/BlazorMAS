# S01-search-location — UC-01 SearchLocation (query + service)
plan_id: 20261107-weather-forecast | wave: 2 | review batch: R1 | depends on: S00-setup | security-sensitive: yes — user free text leaves the system (length limit, validation)
context: UC-01 | EC-01a, EC-01b | Location, LocationQuery | tests: UC-01, EC-01a, EC-01b
skeleton: 1 210 chars | critical: 0 chars | TODOs: 3

<!-- context:begin -->
### Use case
### UC-01: SearchLocation
- **Actor:** Anonymous User
- **Precondition:** Weather page is open
- **Steps:**
  1. User types a place name or postal code (any country) into the search field
  2. After a debounce and at least 2 characters, the system queries the geocoding provider
  3. System shows a result list with name, region and country per Location
- **Success:** Matching Locations are listed and one can be selected

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01a | UC-01 | Query shorter than 2 characters | No provider call, no result list |
| EC-01b | UC-01 | Provider returns no match | German hint "Kein Ort gefunden" |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Location | Selectable place (name, region, country, latitude, longitude, time zone) found by place name or postal code | Value Object |
| LocationQuery | User-entered search text (place name or postal code, any country) | Value Object |

### Tests
- `LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations`
- `LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations`
- `LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall`
- `LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult`
<!-- context:end -->

## Scope
UC-01 domain + Application service only. Open-Meteo provider, EC-01c, EC-01d and the search UI follow in S02. The "Kein Ort gefunden" hint (EC-01b) is rendered in S02; here EC-01b = empty result.

## Decisions
1. `LocationQuery.Create`: trim; null/whitespace or shorter than `MIN_LENGTH` → returns `null`; longer than `MAX_LENGTH` → keep the first `MAX_LENGTH` chars (no exception).
2. `Location` ctor: `name`/`country` null or whitespace → `ArgumentException`; latitude outside −90..90 or longitude outside −180..180 → `ArgumentOutOfRangeException`; `region`/`timeZone` optional (null allowed, stored trimmed).
3. Services return domain value objects directly — no DTOs.
4. `LocationSearchService` is `public sealed`, primary ctor `(ILocationProvider locationProvider, ILogger<LocationSearchService> logger)`; registered `AddScoped<ILocationSearchService, LocationSearchService>()` in `AddApplication`.
5. Exceptions of the provider (incl. `OperationCanceledException`) are not caught in the service.
6. Never log the raw search text (privacy); log only its length / result count.

## Files per Layer
- domain: `BlazorMAS.Domain/Locations/Location.cs` (new), `BlazorMAS.Domain/Locations/LocationQuery.cs` (new)
- application: `BlazorMAS.Application/Locations/ILocationProvider.cs` (new), `BlazorMAS.Application/Locations/ILocationSearchService.cs` (new), `BlazorMAS.Application/Locations/LocationSearchService.cs` (new — no block; TODO: UC-01, EC-01a, EC-01b), `BlazorMAS.Application/DependencyInjection.cs` (change: register service)
- infrastructure: none | migration: none
- ui: none
- tests: `BlazorMAS.Application.Tests/BlazorMAS.Application.Tests.csproj` (new — MSTest.Sdk, refs Application), `BlazorMAS.Application.Tests/Locations/LocationSearchServiceTests.cs` (new, with hand-written `FakeLocationProvider` counting calls), `BlazorMAS.slnx` (change: add test project)

## Reference
- domain: none | application: `BlazorMAS.Application/DependencyInjection.cs` | infrastructure: none | ui: none

## Uses
- S00-setup: `BlazorMAS.Application/DependencyInjection.cs` (DependencyInjection.AddApplication), `BlazorMAS.Application/BlazorMAS.Application.csproj`

## Skeleton (contracts only)
### `BlazorMAS.Domain/Locations/LocationQuery.cs` (domain)
```csharp
namespace BlazorMAS.Domain.Locations;

public sealed record LocationQuery
{
    public const int MIN_LENGTH = 2;
    public const int MAX_LENGTH = 100;
    public string Value { get; }
    private LocationQuery(string value) => Value = value;
    public static LocationQuery? Create(string? input) => throw new NotImplementedException(); // TODO: EC-01a; decision 1
}
```

### `BlazorMAS.Domain/Locations/Location.cs` (domain)
```csharp
namespace BlazorMAS.Domain.Locations;

public sealed record Location
{
    public string Name { get; }
    public string? Region { get; }
    public string Country { get; }
    public double Latitude { get; }
    public double Longitude { get; }
    public string? TimeZone { get; }
    public Location(string name, string? region, string country, double latitude, double longitude, string? timeZone)
        => throw new NotImplementedException(); // TODO: decision 2
}
```

### `BlazorMAS.Application/Locations/ILocationProvider.cs` + `ILocationSearchService.cs` (application)
```csharp
namespace BlazorMAS.Application.Locations;

public interface ILocationProvider
{
    Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken);
}

public interface ILocationSearchService
{
    Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default);
}
```

## Critical code
none
