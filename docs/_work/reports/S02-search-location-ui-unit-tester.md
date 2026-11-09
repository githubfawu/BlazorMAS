# Unit Tester Report — S02-search-location-ui

plan_id: 20261107-weather-forecast | slice: S02-search-location-ui | layer: Infrastructure

## Test matrix coverage

| ID | Aggregate | Scenario | Expected | Test Name | Status |
|----|-----------|----------|----------|-----------|--------|
| EC-01c | Location | Provider returns error status (500) | Throws WeatherProviderUnavailableException | `LocationSearch_EC01c_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException` | ✅ |
| EC-01c | Location | Provider unreachable (HttpRequestException) | Throws WeatherProviderUnavailableException | `LocationSearch_EC01c_WhenNetworkFails_ThrowsWeatherProviderUnavailableException` | ✅ |
| EC-01d | Location | Same place name exists several times | Result list includes region and country | `LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry` | ✅ |

## Deliverables

- `BlazorMAS.Infrastructure.Tests/BlazorMAS.Infrastructure.Tests.csproj` (new — MSTest.Sdk, net10.0, refs `BlazorMAS.Infrastructure`, mirrors `BlazorMAS.Application.Tests`)
- `BlazorMAS.Infrastructure.Tests/MSTestSettings.cs` (new — method-level parallelization, mirrors Application.Tests)
- `BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoLocationProviderTests.cs` (new — hand-written `FakeHttpMessageHandler`, no mocking library)
- `BlazorMAS.slnx` (change — test project added)

## Notes

- EC-01c covered with two variants per decision 8: HTTP 500 response and thrown `HttpRequestException` (network failure). Both map to `WeatherProviderUnavailableException` via the provider's error mapping.
- EC-01d uses JSON with two "Frankfurt" entries (different `admin1`/`country`); asserts both `Region` and `Country` are carried into the `Location` results for disambiguation.
- No real HTTP calls; `HttpClient` is constructed over the fake handler with the provider's `BASE_ADDRESS`.
- Test run command: `dotnet test BlazorMAS.Infrastructure.Tests/BlazorMAS.Infrastructure.Tests.csproj -- --output minimal` (MSTest.Sdk uses Microsoft.Testing.Platform; VSTest flags like `--logger` are not supported).

## Results

3/3 passed | 0 failed | 0 skipped

Ready for reviewer-blazor.
