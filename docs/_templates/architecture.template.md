---
type: architecture
plan_id: {plan_id}
pbi: ""
feature: {Feature Name}
status: active
created: {YYYY-MM-DD}
updated: {YYYY-MM-DD}
tags: [feature, blazor]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# Architecture — {Feature Name}

## Key Domain Entities

One row per distinct file under the Domain project (sourced from `plan.md` file lists; notes
reused/trimmed from the plan — never invented).

| Entity / Value Object / Enum | File | Note |
|------------------------------|------|------|
| {Name} | `../../../{Project}/{Folder}/{File}.cs` | {one line} |

## Components

```mermaid
graph TD
    UI[UI — Blazor components] --> APP[Application services]
    APP --> DOM[Domain]
    INFRA[Infrastructure — providers, cache] -.implements.-> APP
```

## Dependency Rules

- `UI → Application → Domain`
- `Infrastructure` implements Application interfaces; never referenced by Domain or Application.
- Components call Application services via DI — never `DbContext`/HTTP directly.

## Flows

```mermaid
sequenceDiagram
    participant U as User
    participant P as Page
    participant S as Service
    participant Pr as Provider
    U->>P: {action}
    P->>S: {call}
    S->>Pr: {call}
    Pr-->>S: {result}
    S-->>P: {result}
    P-->>U: {render}
```
