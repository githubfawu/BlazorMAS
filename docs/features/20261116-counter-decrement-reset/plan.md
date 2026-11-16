---
type: plan
plan_id: 20261116-counter-decrement-reset
feature: Counter: Decrement & Reset
status: complete
created: 2026-11-16
updated: 2026-11-16
tags: [feature, blazor]
related: [README.md, architecture.md, decisions.md, requirements.md]
archived: true
archived_date: 2026-11-16
---
# Implementation Plan — 20261116-counter-decrement-reset
date: 2026-11-16
requirements: docs/features/20261116-counter-decrement-reset/requirements.md

## Tech Stack
- Language: C# 14 (.NET 10)
- Architecture: Vertical slices; per requirements D1 **no** Domain/Application/Infrastructure projects — logic stays in `Counter.razor` `@code`
- ORM: none (no persistence)
- Frontend: Blazor Web App (Interactive Server), Bootstrap
- Testing: MSTest (`MSTest.Sdk`) + bUnit 2.x component tests in new project `BlazorMAS.Tests`
- Real names: solution `BlazorMAS.slnx`, UI project `BlazorMAS` (not `MAS_BlazorWebApp`)
- Principles: Clean Code, KISS

## Slices

### - [x] S00-setup — Test project BlazorMAS.Tests (Wave 1)
Derived from: Technical Constraints → Tests
Dependencies: none
Size: 3 files (Tests 3), 0 tests
Security-sensitive: no
Review batch: R1

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain / Application / Infrastructure | n/a (D1) | — | — |
| UI | — | — | — |
| Tests | MSTest + bUnit project, solution entry | `BlazorMAS.Tests/BlazorMAS.Tests.csproj` (new), `BlazorMAS.Tests/MSTestSettings.cs` (new, template), `BlazorMAS.slnx` (change) | Requirements |

### - [x] S01-increment-count — UC-01 Increment (Wave 2)
Derived from: UC-01, EC-01a, EC-01b
Dependencies: S00-setup
Size: 2 files (UI 1, Tests 1), 3 tests
Security-sensitive: no
Review batch: R1

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain / Application / Infrastructure | n/a (D1) | — | — |
| UI | Counter: public `[Parameter] InitialCount` test hook (negative → clamped to 0), `OnInitialized`, `disabled` on "Click me", guard in `IncrementCount` | `BlazorMAS/Components/Pages/Counter.razor` (change) | Glossary: Counter, Count, Increment, InitialCount |
| Tests | `Counter_UC01_Increment_FromZero_ShowsOne`, `Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled`, `Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero` | `BlazorMAS.Tests/Components/Pages/CounterIncrementTests.cs` (new) | UC/EC IDs |

### - [x] S02-decrement-count — UC-02 Decrement (Wave 3)
Derived from: UC-02, EC-02a, EC-02b
Dependencies: S01-increment-count (same file `Counter.razor`; tests use Increment)
Size: 2 files (UI 1, Tests 1), 3 tests
Security-sensitive: no
Review batch: R2

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain / Application / Infrastructure | n/a (D1) | — | — |
| UI | "Decrement" button (`btn btn-secondary`, after "Click me"), `DecrementCount` | `BlazorMAS/Components/Pages/Counter.razor` (change) | Glossary: Decrement |
| Tests | `Counter_UC02_Decrement_FromTwo_ShowsOne`, `Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled`, `Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled` | `BlazorMAS.Tests/Components/Pages/CounterDecrementTests.cs` (new) | UC/EC IDs |

### - [x] S03-reset-count — UC-03 Reset (Wave 4)
Derived from: UC-03, EC-03a, EC-03b
Dependencies: S02-decrement-count (EC-03b asserts the "Decrement" button)
Size: 2 files (UI 1, Tests 1), 3 tests
Security-sensitive: no
Review batch: R2

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain / Application / Infrastructure | n/a (D1) | — | — |
| UI | "Reset" button (`btn btn-outline-danger`, after "Decrement"), `ResetCount` | `BlazorMAS/Components/Pages/Counter.razor` (change) | Glossary: Reset |
| Tests | `Counter_UC03_Reset_FromFive_ShowsZero`, `Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled`, `Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled` | `BlazorMAS.Tests/Components/Pages/CounterResetTests.cs` (new) | UC/EC IDs |

## Dependency Graph
Wave 1: S00-setup
Wave 2: S01-increment-count — depends on S00
Wave 3: S02-decrement-count — depends on S01
Wave 4: S03-reset-count — depends on S02

Strictly sequential: all UI slices change the same file `Counter.razor`; the user wants slices worked one by one.

## Coverage
| ID | Slice |
|----|-------|
| UC-01, EC-01a, EC-01b | S01 |
| UC-02, EC-02a, EC-02b | S02 |
| UC-03, EC-03a, EC-03b | S03 |

## Size Overview
| Slice | Files | Tests | Skeleton chars | Critical chars | TODOs | Within limits |
|-------|-------|-------|----------------|----------------|-------|---------------|
| S00-setup | 3 | 0 | ~420 | 0 | 0 | ✅ |
| S01-increment-count | 2 | 3 | ~440 | 0 | 3 | ✅ |
| S02-decrement-count | 2 | 3 | ~270 | 0 | 2 | ✅ |
| S03-reset-count | 2 | 3 | ~270 | 0 | 2 | ✅ |

## Review Batches
| Batch | Slices | Reason |
|-------|--------|--------|
| R1 | S00-setup, S01-increment-count | test infrastructure + change to existing Increment incl. test hook |
| R2 | S02-decrement-count, S03-reset-count | the two new Counter buttons |

Security review: once over all slices at the end (no security-sensitive slices).

## Resolved Decisions (revision 1)
- Requirement context is copied manually into each slice file (`<!-- context:begin -->` … `<!-- context:end -->`); no script.
- `InitialCount`: public `[Parameter] public int InitialCount`, added to the glossary; Out of Scope notes it is a test hook only, not exposed by any UI.
- Negative `InitialCount` is clamped to 0 → new EC-01b in S01.
- Button order: "Click me" | "Decrement" | "Reset".
- UC-02 / UC-03 tests reach Count 2 / 5 by clicking "Click me", not via the hook.

## Open Questions
none
