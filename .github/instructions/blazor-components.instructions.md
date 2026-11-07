---
description: 'Guidelines for Blazor Web App (Interactive Server) components in MAS_BlazorWebApp'
applyTo: 'MAS_BlazorWebApp/**/*.razor,MAS_BlazorWebApp/**/*.razor.cs,MAS_BlazorWebApp/Program.cs'
---

# Blazor Components — MAS_BlazorWebApp

## Structure
- Routable pages: `Components/Pages/` with `@page`; name after the use case
- Reusable components: `Components/{Feature}/` or `Components/Shared/`
- Layout and navigation: `Components/Layout/` (`MainLayout.razor`, `NavMenu.razor`)
- Global usings for components: `Components/_Imports.razor`

## Render Mode
- App is configured with `AddInteractiveServerComponents()` / `AddInteractiveServerRenderMode()`
- Interactive pages declare `@rendermode InteractiveServer`; static pages need no render mode

## Conventions
- Inject Application service interfaces only (`@inject IOrderService OrderService`) — never `DbContext`, repositories or Domain entities
- Bind to DTOs/view models, not Domain entities
- Forms: `EditForm` + `DataAnnotationsValidator`, unique `FormName`; validation is repeated server-side in the Application layer
- Show loading and error states; disable submit buttons while busy
- Use `EventCallback` for child-to-parent communication
- Larger logic belongs in a code-behind (`.razor.cs`, `partial class`) or an Application service
- Implement `IDisposable`/`IAsyncDisposable` when subscribing to events or timers

## Data Access
- Blazor Server circuits are long-lived: Infrastructure uses `IDbContextFactory<AppDbContext>` with short-lived contexts
- Never call `.Result` / `.Wait()`; use `async`/`await` with `OnInitializedAsync`

## Security
- Protect pages with `[Authorize]` / `<AuthorizeView>` once authentication exists
- Avoid `MarkupString` with user input; never build JS via string concatenation for `IJSRuntime`
- Keep `app.UseAntiforgery()` in `Program.cs`

## Styling
- Bootstrap (template default) plus component-scoped CSS (`Component.razor.css`)
