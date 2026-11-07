---
description: "Conventions for persistent, editor-agnostic documentation under docs/ (plain frontmatter metadata + relative markdown links). Applies to any direct edit under docs/, not only orchestrator-driven changes."
applyTo: "docs/**/*.md"
---

# Documentation Conventions (docs/)

See [feature-documentation SKILL.md](../skills/feature-documentation/SKILL.md) for the full per-feature
rules, and [docs/README.md](../../docs/README.md) for the overall `docs/` structure (`_work`, `features`,
`adr`). Summary:

- Per-feature docs live in `docs/features/{PBI-or-plan_id}-{feature-slug}/`: `README.md`, `architecture.md`, `decisions.md` are required; `obstacles.md`, `runbook.md` are optional and only created when a real obstacle/operational step exists.
- Copy new files from `docs/_templates/*.template.md` — never invent a different structure.
- Every file carries the shared frontmatter (`type`, `plan_id`, `pbi`, `feature`, `status`/`updated`, `tags`, `related`). `tags` beyond `feature`/`backend` must trace 1:1 to real DDD glossary terms. `related` lists plain relative filenames; cross-reference files in the document body using standard markdown links (`[Architecture](./architecture.md)`) — no wikilinks or other tool-specific syntax, so the docs stay fully portable across editors and Git hosts.
- `decisions.md` and `obstacles.md` are single running logs (dated headings, newest first) — never one file per entry.
- A **feature-scoped** decision goes in that feature's `decisions.md`. A decision that's architecturally significant **beyond one feature** (pattern deviation, new dependency, cross-feature trade-off) belongs in `docs/adr/NNNN-title.md` instead — never duplicate the full write-up in both places, cross-link.
- No raw session transcripts, no full review/security report pastes, no speculative content. Compact, outcome-focused entries only.
- **Never** write secrets, credentials, API keys, tokens, connection strings, passwords, private keys, or other confidential values into any file under `docs/` — no exceptions. Reference configuration keys by name/location only.
- Anti-hallucination: every claim traces to `docs/_work/requirements.md`, `docs/_work/plan.md`, real source files, real build/test output, or literal gate text. Unknowns → `[TODO]`. Human-intent gaps → `[ASK USER]`.
- Size budget: `README.md` ≤150 lines, `architecture.md` ≤120 lines, `decisions.md` ≤200 lines — consolidate the oldest content into a summary bullet list before exceeding it, rather than letting the file grow unbounded.
sourced only from `MAS_BlazorWebApp.Domain/**` file links
- `docs/_work/requirements.md` and `docs/_work/plan.md` describe only the currently in-flight feature and are gitignored; once a feature finishes (orchestrator Phase 5) they are moved (not copied) into `docs/features/{folder}/` and stamped `archived: true`, becoming versioned.

**Scope note:** this convention applies to the Blazor orchestrator track (`clarify-blazor` →
`documenter-blazor`), which writes `docs/_work/requirements.md` /
`docs/_work/plan.md` while a feature is in flight and archive into `docs/features/{folder}/` at Phase 5.
