---
name: new-slice
description: "Implement one vertical slice from an approved plan (skips clarification phase). Use when docs/_work/requirements.md and docs/_work/plan.md already exist. Works in VS Code Chat and Copilot CLI."
agent: implementer-blazor
argument-hint: "Provide the slice_id from docs/_work/plan.md — e.g.: slice-1-placeorder"
---

Implement the vertical slice: **${input:sliceId:Enter slice_id from docs/_work/plan.md, e.g. slice-1-placeorder}**

Follow this exact order:

1. Read `docs/_work/requirements.md` (DDD glossary + UC/EC IDs for this slice)
2. Read `docs/_work/plan.md` (layer breakdown for this slice)
Domain → Application → Infrastructure → UI
4. Run `dotnet build` — fix all errors before continuing
5. Run `dotnet test` — fix all failures before continuing
6. Signal completion with a summary report

All naming must match the DDD glossary in `docs/_work/requirements.md` exactly.
