---
type: obstacles-log
plan_id: 20261107-weather-forecast
pbi: ""
feature: Weather Forecast
status: complete
created: 2026-11-10
updated: 2026-11-10
tags: [obstacles, blazor, weather]
related: [README.md, architecture.md, decisions.md, requirements.md, plan.md]
---

# Obstacles Log

## 2026-11-10 — Implementer agents used generic names `MAS_BlazorWebApp.*` instead of on-disk `BlazorMAS.*`

**Context:** The implementer agents used generic names `MAS_BlazorWebApp.*` instead of on-disk `BlazorMAS.*`.

**Resolution:** A stray `MAS_BlazorWebApp` folder and slnx entry were removed.

**Rationale:** The project names on disk are `BlazorMAS.*` and not `MAS_BlazorWebApp.*`.

## 2026-11-10 — Test projects must use `MSTest.Sdk/4.0.2` because global.json sets the Microsoft.Testing.Platform runner

**Context:** The test projects must use `MSTest.Sdk/4.0.2` because global.json sets the Microsoft.Testing.Platform runner.

**Resolution:** MSTest 4 API changes (Assert.Throws, Assert.HasCount).

**Rationale:** The test runner is required for the .NET 10 SDK.

## 2026-11-10 — Bootstrap Icons missing in wwwroot/lib/bootstrap-icons

**Context:** Bootstrap Icons missing in wwwroot/lib/bootstrap-icons.

**Resolution:** Downloaded from the official v1.11.3 release (MIT) before S08.

**Rationale:** Bootstrap Icons are required for the UI.

## 2026-11-10 — bUnit 2.0.66 pulled vulnerable transitive AngleSharp 1.3.0 → explicit pin

**Context:** bUnit 2.0.66 pulled vulnerable transitive AngleSharp 1.3.0 → explicit pin.

**Resolution:** Explicit pin in BlazorMAS.Tests.csproj added to silence GHSA-pgww-w46g-26qg from transitive bunit dependency — needs NuGet-policy decision.

**Rationale:** The explicit pin is required to silence the vulnerability.

## 2026-11-10 — Several local-agent calls returned empty answers and were retried/verified manually

**Context:** Several local-agent calls returned empty answers and were retried/verified manually.

**Resolution:** Retried/verified manually.

**Rationale:** The local-agent calls returned empty answers.

## Related Documentation

- [README](./README.md)
- [Architecture](./architecture.md)
- [Decisions](./decisions.md)
- [Requirements](./requirements.md)
- [Plan](./plan.md)
