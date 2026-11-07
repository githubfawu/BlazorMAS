---
description: 'Maintenance and consistency rules for orchestrator agent definitions (orchestrator-*.agent.md)'
applyTo: '**/orchestrator-*.agent.md'
---

# Maintaining Orchestrator Agents

These rules apply when you **edit** an orchestrator definition. They do not describe a runtime workflow — the workflow of each orchestrator lives only in its own `.agent.md`.

## Single Source of Truth
- Phases, gates, gate texts, fix rounds, failure handling, status format and the agent run log format are defined **only** in the orchestrator's `.agent.md`. Do not copy them into instructions, skills, prompts or other agents — link instead.
- A workflow shared by two or more orchestrators goes into a skill that each orchestrator references explicitly. Never put it into an `applyTo` instruction.
- Keep this file technology-neutral: no stack- or orchestrator-specific steps here.

## Change Propagation
When you change one of the items below, update the listed files in the same change — or state in your answer which ones still need it:

| Changed in the orchestrator | Also check / update |
|-----------------------------|---------------------|
| Agent run log format (fields, `cause`, call counts) | validator agent (`Inputs` → expected `run_log` shape, scoring rules) |
| Phases, phase numbers, gate names or gate texts | handoffs in the orchestrator frontmatter, `.github/prompts/resume-workflow.prompt.md`, documenter (gate log), validator |
| Delegation parameters of a subagent (`mode`, `scope`, `layer`, …) | that subagent's `argument-hint` and workflow |
| Slice file template (sections such as `## Skeleton`, `## Reference`) | planner (template + rules) and every agent that reads slice files (implementer, unit-tester, reviewers, validator) |
| Report file names under `docs/_work/reports/` | the subagents that write them |
| `agents:` list | the `## Available Agents` section of the same file |

## Consistency Checks Before Finishing
- Every agent named in the body is in the `agents:` frontmatter list, and vice versa.
- Phase numbers and gate names are identical in body, handoffs and status format.
- Artefact paths (`docs/_work/requirements.md`, `docs/_work/plan.md`, `docs/_work/slices/`, `docs/_work/reports/`) match what the producing agent writes.
- Every "as shown above" / "see below" reference points to content that exists in the same file.
- Size budget per `agent-customization-conventions.instructions.md`.
