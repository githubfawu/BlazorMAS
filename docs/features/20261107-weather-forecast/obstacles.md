---
tags: [feature, blazor]
---

# Obstacles and Known Issues

## Root Causes and Resolutions

Based on the gate log and review process, the following issues were identified during the implementation:

1. **Test Implementation Gaps**
   - Issue: UC-03/EC-03a/EC-03b bUnit tests in BlazorMAS.Tests are placeholders and do not verify behaviour
   - Resolution: Placeholder tests remain but are noted as incomplete

2. **UI Implementation Limitations**
   - Issue: Fire-and-forget load patterns in Weather.razor lead to exceptions being lost
   - Resolution: Not addressed in current implementation, remains open

3. **Security Considerations**
   - Issue: Exceptions lost in Weather.razor fire-and-forget load
   - Resolution: Not addressed in current implementation, remains open

## Open Points

The following issues were accepted as open during the review process:

- R1-02: EC-01c only HTTP 500 tested
- R1-03: catch(Exception) in LocationSearch.razor
- R1-04: results are li with onclick, not keyboard accessible
- R1-05: no trim before min length check
- R3-01: invalid provider data not mapped to WeatherProviderUnavailableException
- R3-02: GetWeatherForecastAsync ~104 lines
- R3-03: EC-02c/EC-02d cache tests seed the cache by hand
- R4-01..R4-03: UC-03/EC-03a/EC-03b bUnit tests in BlazorMAS.Tests are placeholders and do not verify behaviour
- R4-04: fake cannot control load completion
- R4-05/R4-21: Weather.razor sets _selectedLocation before load succeeds
- R4-06: fire-and-forget load
- R4-07: superseded load clears _loading
- R4-08: icon HTML shown as text, labels missing
- R4-09: "Heute" from server clock
- R4-22..R4-26: test fake/using/Task.Delay/weak assertions
- S-01: exceptions lost in Weather.razor fire-and-forget load

## Deferred Items

Several items were deferred for future work:

- R1-19: Stray folders MAS_BlazorWebApp.Application.Tests/, BlazorMAS.Domain.Tests dupes — delete needs confirmation
- R4-14: bootstrap-icons.min.css and fonts missing in BlazorMAS/wwwroot/lib/bootstrap-icons — manual step
- S-03: Cache size limit
- S-05: Moq package in tests needs justification or removal