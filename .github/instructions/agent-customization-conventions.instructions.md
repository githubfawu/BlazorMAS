---
description: "Size budgets for agent customization files (SKILL.md, .agent.md, .instructions.md, copilot-instructions.md) — keeps context-window cost predictable and avoids Claude/Copilot ignoring buried rules in bloated files. Grounded in Anthropic's official Skill authoring guidance; the instructions/agent numbers are repo conventions, not vendor-mandated limits."
applyTo: ".github/agents/**/*.md,.github/instructions/**/*.md,.github/skills/**/*.md,.github/prompts/**/*.md,.github/copilot-instructions.md"
---

# Agent Customization File Size Budgets

Every customization file competes for the same context window as the user's actual request. Keep
each file only as long as its job requires — split detail into a referenced skill or template instead
of growing the file that's loaded on every turn.

## Skills (`SKILL.md`) — ≤400 lines

Anthropic's official [Skill authoring best practices](https://platform.claude.com/docs/en/agents-and-tools/agent-skills/best-practices)
states: *"Keep SKILL.md body under 500 lines for optimal performance"* — it's an explicit checklist
item, not a suggestion. This repo uses **≤400 lines** as a stricter internal buffer under that
official ceiling. When a skill grows past it:

- Move detailed reference material into a separate file next to `SKILL.md` and link to it once,
  directly from `SKILL.md` (never nest references — Claude may only partially read a file referenced
  from another referenced file).
- Keep `SKILL.md` itself as the overview/navigation layer.

## Instructions (`.instructions.md`, `copilot-instructions.md`) — ≤200 lines

There is no vendor-mandated line count here. Anthropic's [Claude Code best practices](https://code.claude.com/docs/en/best-practices)
only states the qualitative principle: *"If your CLAUDE.md is too long, Claude ignores half of it
because important rules get lost in the noise."* The same applies to `copilot-instructions.md` and
`.instructions.md` files in VS Code. **≤200 lines** is this repo's own working budget for that
principle — not an official limit. When a file grows past it:

- **Split by concern (Single Responsibility Principle), not just by size.** One narrow `applyTo` glob
  per sub-concern, instead of one large catch-all file (e.g. separate files per Clean Architecture
  layer), optionally with one thin **index** file — broad `applyTo`, body only a routing table, no
  detailed rules of its own. Apply this shape to any oversized
  topic: split the detail into narrow files, keep (at most) one thin index file for orientation.
- Move anything that's really a one-time workflow (not an always-relevant rule) into a skill or
  prompt file instead.
- Some pre-existing instruction files in this repo exceed 200 lines — trim opportunistically when you
  touch one for an unrelated reason, but don't block unrelated work solely to enforce this budget.

## Custom agents (`.agent.md`) — no official or repo-wide line limit

Neither the [VS Code custom agents docs](https://code.visualstudio.com/docs/agent-customization/custom-agents)
nor the [Claude Code subagents docs](https://code.claude.com/docs/en/sub-agents) define a body line
limit for an individual agent file. The only officially documented budget is the **combined
`description` field across all agents**: Claude Code warns at a 15,000-token total. Practical
consequences for this repo:

- Keep each agent's frontmatter `description` short and specific — it's the one field with a real,
  measured cost ceiling shared across every agent in the workspace.
- A long agent body (e.g. a 5-phase orchestrator, or a per-layer implementer with code templates) is
  not itself a problem — but if an agent's body duplicates content that already exists in a skill or
  instructions file, reference it instead of inlining it again.
- Prefer decomposition (splitting a workflow into multiple agents with handoffs, or extracting a
  reusable checklist into a skill) over shrinking an agent purely to hit a line target.
- **Soft watch-threshold (informational only, never a hard fail):** an agent past **~250 lines** is
  worth a manual look at Step 2's misplaced-content check (large code templates, big reference tables)
  before assuming the length is justified. This is a trigger to *check*, not a violation to *fix* — a
  genuinely code-template-heavy implementer or a 5-phase orchestrator can legitimately stay above it.

## Summary

| File type | Budget | Source |
| --- | --- | --- |
| `SKILL.md` | ≤400 lines (official ceiling: 500) | [Anthropic Skill authoring best practices](https://platform.claude.com/docs/en/agents-and-tools/agent-skills/best-practices) |
| `.instructions.md` / `copilot-instructions.md` | ≤200 lines (repo convention, no official number) | [Claude Code best practices](https://code.claude.com/docs/en/best-practices) (qualitative) |
| `.agent.md` | no line limit; **~250 lines is an informational watch-threshold**, not a violation; keep `description` short | [VS Code custom agents](https://code.visualstudio.com/docs/agent-customization/custom-agents), [Claude Code subagents](https://code.claude.com/docs/en/sub-agents) (15k-token combined `description` budget) |
