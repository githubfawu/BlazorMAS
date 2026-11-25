# S00-setup — Testprojekt-Grundlage (kein UC)
plan_id: 20261125-weather-forecast | wave: 1 | review batch: R1 | depends on: — | security-sensitive: no
context: - | - | - | tests: -
skeleton: 0 chars | critical: 0 chars | TODOs: 0

## Scope
Richtet das im Repo vorhandene, aber leere Testprojekt `BlazorMAS.Tests` ein: die `.csproj`
fehlt aktuell (Ordner enthält nur bin/obj/TestResults) und das Projekt ist nicht in
`BlazorMAS.slnx`. Ohne diesen Slice ist kein Test aus S01–S05 ausführbar. Kein UC, kein Produktivcode.

## Decisions
1. MSTest-Klassikvorlage net10.0 (`dotnet new mstest`): Pakete `Microsoft.NET.Test.Sdk`,
   `MSTest.TestAdapter`, `MSTest.TestFramework` — alle `Microsoft.*`, policy-konform. Kein `MSTest.Sdk`.
2. `ProjectReference` → `BlazorMAS/BlazorMAS.csproj`; Root-Namespace `BlazorMAS.Tests`.
3. Projekt in `BlazorMAS.slnx` aufnehmen: `<Project Path="BlazorMAS.Tests/BlazorMAS.Tests.csproj" />`.
4. Kein bUnit-Paket (Anforderung: keine Komponenten-Tests).

## Files per Layer
- tests: `BlazorMAS.Tests/BlazorMAS.Tests.csproj` (new), `BlazorMAS.slnx` (change: Testprojekt ergänzt)

## Reference (one existing file per layer to copy the pattern from)
- tests: none (kein Testprojekt im Repo)

## Uses (real files from earlier slices — paths only)
- none

## Skeleton (contracts only)
none — nur Projekteinrichtung, keine Quellcodedateien.

## Critical code
none
