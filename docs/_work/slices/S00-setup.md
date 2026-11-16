# S00-setup — Test project BlazorMAS.Tests (MSTest + bUnit)
plan_id: 20261116-counter-decrement-reset | wave: 1 | review batch: R1 | depends on: — | security-sensitive: no
context: - | - | - | tests: -
skeleton: 420 chars | critical: 0 chars | TODOs: 0

<!-- context:begin — copied verbatim from docs/_work/requirements.md; do not edit by hand -->
### Use case
none (infrastructure slice)

### Technical constraint
- Tests: new test project `BlazorMAS.Tests` (MSTest + bUnit) with component tests covering UC-01..UC-03 and EC-01a..EC-03b; test names follow the derivation above (`Counter_UCnn_...` / `Counter_ECnnx_...`)

### Edge cases
none

### Glossary
none

### Tests
none
<!-- context:end -->

## Scope
Infrastructure-only slice: creates the new test project required by the Technical Constraints ("Tests"). No production code change, no test methods (first tests come in S01).

## Decisions
1. Create the project with the CLI so SDK/package versions are real, not guessed: `dotnet new mstest -n BlazorMAS.Tests -o BlazorMAS.Tests`, then `dotnet add BlazorMAS.Tests package bunit` (latest stable 2.x), `dotnet add BlazorMAS.Tests reference BlazorMAS/BlazorMAS.csproj`, `dotnet sln BlazorMAS.slnx add BlazorMAS.Tests/BlazorMAS.Tests.csproj`.
2. Keep the template's `MSTestSettings.cs` unchanged; delete the template's `Test1.cs` (no placeholder tests).
3. bUnit 2.x is required (its `BunitContext` does not clash with MSTest's `TestContext`).
4. Verification for this slice is `dotnet build BlazorMAS.slnx` only — the project has no tests yet.
5. Target framework `net10.0`; keep template defaults (`Nullable`, `ImplicitUsings`).

## Files per Layer
- domain: n/a (requirements D1)
- application: n/a (D1)
- infrastructure: n/a (D1) | migration: none
- ui: none
- tests: `BlazorMAS.Tests/BlazorMAS.Tests.csproj` (new), `BlazorMAS.Tests/MSTestSettings.cs` (new — template), `BlazorMAS.slnx` (change: add test project)

## Reference
- tests: none (first test project) | build: `BlazorMAS/BlazorMAS.csproj` (target framework, nullable settings)

## Uses
- none

## Skeleton (contracts only)
### `BlazorMAS.Tests/BlazorMAS.Tests.csproj` (tests)
```xml
<Project Sdk="MSTest.Sdk/{version written by dotnet new mstest}">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="bunit" Version="{latest stable 2.x}" />
    <ProjectReference Include="..\BlazorMAS\BlazorMAS.csproj" />
  </ItemGroup>
</Project>
```

### `BlazorMAS.slnx` (solution)
```xml
<Solution>
  <Project Path="BlazorMAS/BlazorMAS.csproj" />
  <Project Path="BlazorMAS.Tests/BlazorMAS.Tests.csproj" />
</Solution>
```

## Critical code
none
