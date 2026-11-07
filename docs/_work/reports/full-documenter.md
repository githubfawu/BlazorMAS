📄 DOCUMENTATION FINALIZED — 20261107-weather-forecast
Folder: docs/features/20261107-weather-forecast/
Files: README.md, architecture.md, decisions.md, obstacles.md, runbook.md
Archived: requirements.md, plan.md (moved from docs/_work/, stamped archived: true / archived_date: 2026-11-07)
Tests: 64/64 passed (Domain 48, Application 4, Infrastructure 9, UI bUnit 3 — 0 failed, 0 skipped; totals from docs/_work/reports/full-unit-tester.md)
ADR: suggested 3 — awaiting confirmation (see below)

Notes:
- Size budgets OK: README.md 99/150, architecture.md 102/120, decisions.md 93/200. No consolidation needed.
- `docs/_templates/*.template.md` and `docs/adr/` do not exist in this repo; files were scaffolded from the
  feature-documentation skill's frontmatter schema and entry format instead. [TODO] create the templates if
  future features should follow the documented layout.
- obstacles.md created (R1 fix cycle, R3-01 fix cycle, missing Bootstrap Icons assets, MTP/VSTest flag failure);
  runbook.md created (MTP test command, no DB/migrations, in-process cache behaviour).
- Open Points: 21 deferred/accepted findings listed verbatim in README.md.
- Git: please review and commit manually — no git operations were performed.

📐 ADR SUGGESTED
Decision: Test tooling: global.json pins the Microsoft.Testing.Platform runner; test projects use Microsoft.NET.Sdk + MSTest package with EnableMSTestRunner instead of MSTest.Sdk
Why it qualifies: cross-feature trade-off — changes the test command and csproj shape for every future slice/feature (open points R1-05 / R2-04)
→ Create docs/adr/NNNN-microsoft-testing-platform-runner.md using docs/adr/TEMPLATE.md? (yes / no)

📐 ADR SUGGESTED
Decision: UI reads Domain types directly — Application exposes no DTOs, _Imports.razor imports BlazorMAS.Domain.* namespaces
Why it qualifies: deviation from the established Clean Architecture pattern in the repository instructions (UI → Application DTOs)
→ Create docs/adr/NNNN-no-dto-layer-domain-types-to-ui.md using docs/adr/TEMPLATE.md? (yes / no)

📐 ADR SUGGESTED
Decision: Bootstrap Icons v1.11.3 loaded from a pinned jsDelivr CDN with SHA-384 SRI in App.razor instead of local wwwroot assets
Why it qualifies: new external runtime dependency in the shared layout, overriding slice S08 decision 7 — applies beyond this feature
→ Create docs/adr/NNNN-cdn-pinned-bootstrap-icons.md using docs/adr/TEMPLATE.md? (yes / no)
