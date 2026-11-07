---
description: 'Vertical slice rules for docs/_work/plan.md (Domain, Application, Infrastructure, UI, Tests)'
applyTo: 'docs/_work/plan.md'
---

# Vertical Slices

> Details: [slice-verticals skill](../skills/slice-verticals/SKILL.md)

- One slice = exactly one UC-* use case (or a part of it), delivered end-to-end and independently testable
- Size limits per slice: max. 1 aggregate root, 2 service methods, 1 page + 1 component, 5 tests, 10 new or changed files; per layer max. 4 files — split the slice if exceeded
- Every layer lists its artefacts with exact file paths (each layer is implemented in a separate call with a fresh context)
- Every slice lists artefacts per layer in this order:
  1. **Domain** — entities, value objects, domain exceptions (`MAS_BlazorWebApp.Domain`)
  2. **Application** — service interface + implementation, DTOs, repository interfaces (`MAS_BlazorWebApp.Application`)
  3. **Infrastructure** — EF Core configuration, repository, `AppDbContext` changes, SQLite migration name (`MAS_BlazorWebApp.Infrastructure`)
  4. **UI** — Blazor pages/components under `MAS_BlazorWebApp/Components/Pages` (Interactive Server)
  5. **Tests** — MSTest tests named `{Aggregate}_{UCid}_{Scenario}_{Expected}`
- No API/controller layer and no MediatR — components call Application services directly via DI
- Names come 1:1 from the DDD glossary in `docs/_work/requirements.md`
- Each slice has a checkbox `- [ ] {slice_id}`, dependencies, UC/EC IDs, a security-sensitive flag and a review batch (`R1`, …; max. 3 slices per batch)
- Slices are ordered by dependency; the first slice may create missing layer projects
