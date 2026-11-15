# S01-search-location — implementer report (domain)

✅ LAYER COMPLETE — S01-search-location / domain

## Files created
- `BlazorMAS.Domain/Locations/LocationQuery.cs`
- `BlazorMAS.Domain/Locations/Location.cs`

## Files changed
- none

## Build check
✅ 0 errors after 1 build (`dotnet build BlazorMAS.Domain/BlazorMAS.Domain.csproj`)

## Implementation notes
- `LocationQuery` (sealed record, private ctor, static `Create` factory):
  - `Create` trims the input; `null`/whitespace or length < `MIN_LENGTH` (2) → returns `null` (EC-01a, decision 1).
  - Length > `MAX_LENGTH` (100) → truncated to the first 100 chars, no exception (decision 1).
  - Skeleton contract kept exactly: `MIN_LENGTH`/`MAX_LENGTH` constants, `Value` property, private ctor, `Create(string?)` signature.
- `Location` (sealed record, validated ctor per decision 2):
  - `name`/`country` null or whitespace → `ArgumentException` (with `nameof`).
  - `latitude` outside −90..90 or `longitude` outside −180..180 → `ArgumentOutOfRangeException` (with `nameof`, value, message).
  - `region`/`timeZone` optional (null allowed), stored trimmed; `name`/`country` stored trimmed.
  - Skeleton contract kept exactly: property names/types and ctor signature.
- No framework references; pure C# + `System.*` only. No `DomainException` needed (slice decisions name `ArgumentException`/`ArgumentOutOfRangeException`).

## Assumptions
- none

## Blockers
- none

## Next
application
