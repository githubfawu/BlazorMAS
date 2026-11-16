---
type: architecture
plan_id: {plan_id}
feature: {Feature Name}
status: active
created: {YYYY-MM-DD}
updated: {YYYY-MM-DD}
tags: [feature, blazor]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# {Feature Name} — Architecture

{One line on layering: which layers exist for this feature and why (trace to plan.md).}

## Key Domain Entities

| Entity | File | Note |
|--------|------|------|
| {name} | {relative path from this file} | {one line trimmed from plan.md} |

## Components

```mermaid
flowchart LR
    {components that actually appear in plan.md/source}
```

## Operations

```mermaid
flowchart TD
    {flows/processes/interactions that actually exist — never invented}
```

## Dependency Rules

```mermaid
flowchart LR
    {actual project/layer dependencies only}
```
