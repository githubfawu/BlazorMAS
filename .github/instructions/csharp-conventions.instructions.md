---
description: 'C# coding standards for Blazor applications (short form)'
applyTo: '**/*.cs,**/*.razor'
---

# C# Coding Conventions (short)

Full rules with examples: [csharp-conventions skill](../skills/csharp-conventions/SKILL.md) — read it only for code reviews.

## Naming
- PascalCase: classes, interfaces (`I` prefix), methods, properties, enums and enum values
- camelCase: locals and parameters; private fields `_camelCase`
- Constants: `UPPER_SNAKE_CASE`
- Async methods end with `Async`

## Code
- File-scoped namespaces; explicit access modifiers; `sealed` where not designed for inheritance
- `async`/`await` for all I/O, pass `CancellationToken`; never `.Result`, `.Wait()` or fire-and-forget
- Null checks with `is null` / `is not null`; no null-forgiving `!` and no `#pragma` to hide warnings
- Constructor injection only (primary constructors allowed); no service locator, no `new` for services
- No magic strings/numbers — use constants or configuration
- Catch specific exceptions, log with context, rethrow with `throw;`; never empty `catch`
- Input models use DataAnnotations
- Comments explain WHY, not WHAT

## Blazor
- Event handlers are `async Task`; child components communicate via `[Parameter]` and `EventCallback<T>`
