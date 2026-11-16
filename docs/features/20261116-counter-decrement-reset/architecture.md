# Architecture

## Component Diagram

```mermaid
%%{init: {"theme": "light", "layout": "elk"}}%%
graph TD
    %% Component nodes
    UI["Counter\n(Blazor Component)"]
    
    %% Dependencies
    UI -->|calls| Domain
    UI -->|calls| Application
    UI -->|calls| Infrastructure
    
    %% Interfaces
    Application -->|implements| IApplicationService
    Infrastructure -->|implements| IInfrastructureService
    
    %% Data flow
    UI -.->|state| Domain
    UI -.->|state| Application
    UI -.->|state| Infrastructure
```

## Dependency Rules

```mermaid
%%{init: {"theme": "light", "layout": "elk"}}%%
graph TD
    UI --> Application
    Application --> Domain
    Infrastructure --> Application
```

## Key Domain Entities

| Entity | File | Note |
|--------|-------|------|
| Counter | `BlazorMAS/Components/Pages/Counter.razor` | Component with `currentCount` state |

## Component Structure

The Counter component implements the following methods:
- `IncrementCount()` - Increases count by 1
- `DecrementCount()` - Decreases count by 1
- `ResetCount()` - Sets count to 0

The component manages its own state through the `currentCount` field and uses `InitialCount` parameter for initialization.

## UI Layout

The component displays:
1. Current count value in a paragraph with `role="status"`
2. Three buttons arranged horizontally:
   - "Click me" (primary button) - increments count
   - "Decrement" (secondary button) - decrements count
   - "Reset" (outline-danger button) - resets count to zero

All buttons are conditionally disabled based on the current count value.