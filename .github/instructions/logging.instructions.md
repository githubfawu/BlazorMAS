---
description: 'Logging rules using Microsoft.Extensions.Logging'
applyTo: '**/*.cs,**/*.razor'
---

# Logging

- Use `ILogger<T>` via constructor / primary constructor injection (`@inject ILogger<T>` in components)
- Use structured message templates: `logger.LogInformation("Order {OrderId} placed", orderId)` — no string interpolation
- For hot paths prefer `[LoggerMessage]` source-generated methods
- Levels: `Trace`/`Debug` for diagnostics, `Information` for business events, `Warning` for recoverable issues, `Error` for failures (always pass the exception), `Critical` for app-wide failures
- Never log passwords, tokens, connection strings or personal data (PII)
- Log exceptions once at the boundary that handles them; do not log-and-rethrow repeatedly
- Configure levels in `appsettings.json` / `appsettings.Development.json` (`Logging:LogLevel`)
- Domain layer does not log; Application and Infrastructure may
