---
name: csharp-conventions
description: "C# Conventions Skill: full C# and Blazor coding standards with examples (naming, async, null safety, DI, error handling, validation, review checklist). Read for code reviews or when the short csharp-conventions instruction is not enough."
license: MIT
metadata:
  version: 1.0.0
---

# C# Coding Conventions

Standards and guidelines for C# code in Blazor applications. See also the [csharp-blazor](../csharp-blazor/SKILL.md) skill for detailed patterns.

## Naming Conventions

| Element | Convention | Example |
|---------|-----------|---------|
| Classes | PascalCase | `LoginService`, `UserRepository`, `ProductCard` |
| Interfaces | PascalCase + I prefix | `IAuthService`, `IUserRepository`, `IProductService` |
| Methods | PascalCase | `LoginAsync()`, `GetUserById()`, `ValidateEmail()` |
| Properties | PascalCase | `FirstName`, `CreatedAt`, `IsActive` |
| Private fields | camelCase + `_` prefix | `_userRepository`, `_tokenService`, `_logger` |
| Local variables | camelCase | `user`, `loginRequest`, `isValid` |
| Constants | UPPER_SNAKE_CASE | `MAX_RETRY_COUNT`, `DEFAULT_TIMEOUT_MS`, `MIN_PASSWORD_LENGTH` |
| Enums | PascalCase | `UserRole`, `OrderStatus`, `PaymentMethod` |
| Enum values | PascalCase | `Pending`, `Approved`, `Rejected` |

## File Organization

```
MAS_BlazorWebApp.Domain/
└── Products/                 Product.cs, ProductName.cs (VO), ProductNotFoundException.cs
MAS_BlazorWebApp.Application/
├── Products/                 IProductService.cs, ProductService.cs, ProductDto.cs, IProductRepository.cs
└── DependencyInjection.cs    AddApplication()
MAS_BlazorWebApp.Infrastructure/
├── Persistence/              AppDbContext.cs, Configurations/, Migrations/, Repositories/
└── DependencyInjection.cs    AddInfrastructure(configuration)
MAS_BlazorWebApp/             (UI)
└── Components/
    ├── Pages/                ProductList.razor
    ├── Layout/
    └── Shared/               ProductCard.razor
MAS_BlazorWebApp.Application.Tests/
└── Products/                 ProductServiceTests.cs (MSTest)
```

## Formatting Rules

- **Indentation:** 4 spaces (no tabs)
- **Line length:** Max 120 characters (readability)
Opening brace on its own line (Allman style)
- **Namespaces:** File-scoped (`namespace MyApp.Services;`)
- **Using directives:** Grouped (System, then others, sorted alphabetically)

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using MyApp.Models;
using MyApp.Repositories;

namespace MyApp.Services;

public class AuthService : IAuthService
{
    // Implementation
}
```

## Async/Await Rules

**✅ REQUIRED:** Always use async for I/O operations

```csharp
// ✅ CORRECT
public async Task<User?> GetUserAsync(int id)
{
    return await _userRepository.GetByIdAsync(id);
}

public async Task SaveUserAsync(User user)
{
    await _userRepository.CreateAsync(user);
}

// ❌ WRONG: Blocking on async operation
public User? GetUser(int id)
{
    return _userRepository.GetByIdAsync(id).Result; // Deadlock risk!
}
```

**Method Naming:**
- Async methods: Suffix with `Async` (e.g., `LoginAsync`, `SaveAsync`)
- Sync methods: No suffix (e.g., `Login`, `Save`)

## Null Safety

**✅ CORRECT:** Use `is null` / `is not null`

```csharp
if (user is null)
    throw new ArgumentNullException(nameof(user));

if (email is not null)
    await SendEmailAsync(email);

// Pattern matching
public string GetStatus(User user) => user switch
{
    null => "Unknown",
    { IsActive: true } => "Active",
    _ => "Inactive"
};
```

**❌ WRONG:** Old-style null checks

```csharp
if (user == null) { }      // Don't use ==
if (email != null) { }     // Don't use !=
```

## Visibility & Encapsulation

**✅ CORRECT:** Explicit visibility modifiers

```csharp
public class AuthService
{
    private readonly IUserRepository _userRepository;  // Private field
    
    public AuthService(IUserRepository userRepository)  // Public constructor
    {
        _userRepository = userRepository;
    }
    
    public async Task<LoginResponse> LoginAsync(LoginRequest request)  // Public method
    {
        // Implementation
    }
    
    private bool VerifyPassword(string password, string hash)  // Private helper
    {
        return BCrypt.Verify(password, hash);
    }
}
```

**❌ WRONG:** No visibility modifiers or confusing access

```csharp
class AuthService  // Missing public
{
    IUserRepository _repo;  // No visibility, no underscore
    
    Task<LoginResponse> LoginAsync(LoginRequest request)  // Missing public
    {
    }
}
```

## Comments

**✅ CORRECT:** Comment WHY, not WHAT

```csharp
// User email is unique (enforced by DB), so FirstOrDefault is more appropriate
// than Single (which would throw if not found)
public async Task<User?> GetByEmailAsync(string email)
{
    return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
}

// BCrypt automatically includes salt, so we don't need to store it separately
private string HashPassword(string password)
{
    return BCrypt.HashPassword(password);
}
```

**❌ WRONG:** Comment WHAT (obvious from code)

```csharp
// Get user by email
public async Task<User?> GetByEmailAsync(string email)
{
    return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
}

// Hash the password
private string HashPassword(string password)
{
    return BCrypt.HashPassword(password);
}
```

## Blazor Component Guidelines

### Structure

```razor
@page "/login"
@inject IAuthService AuthService
@inject NavigationManager NavManager
@using YourNamespace.Models

<PageTitle>Login - MyApp</PageTitle>

<div class="login-container">
    <h1>Sign In</h1>
    @if (!string.IsNullOrEmpty(_errorMessage))
    {
        <div class="alert alert-danger">@_errorMessage</div>
    }
    
    <EditForm Model="@_loginForm" OnValidSubmit="@HandleLoginAsync">
        <!-- Form content -->
    </EditForm>
</div>

@code {
    private LoginRequest _loginForm = new();
    private string _errorMessage = string.Empty;
    private bool _isLoading = false;
    
    private async Task HandleLoginAsync()
    {
        // Implementation with error handling
    }
}
```

### Event Handling

```csharp
// ✅ CORRECT: Async event handlers
private async Task HandleLoginAsync()
{
    try
    {
        // Implementation
    }
    catch (Exception ex)
    {
        _errorMessage = "An error occurred";
    }
}

// ❌ WRONG: Fire and forget
private void HandleLogin()
{
    #pragma warning disable CS4014
    LoginAsync();  // Without await
    #pragma warning restore CS4014
}
```

### Child Components

```razor
<!-- Parent component -->
<ProductCard Product="@product" OnAdd="@HandleAddToCart" />

<!-- Child: ProductCard.razor -->
@using YourNamespace.Models

<div class="card">
    <h3>@Product.Name</h3>
    <button @onclick="@HandleClick" class="btn btn-primary">Add</button>
</div>

@code {
    [Parameter]
    public Product Product { get; set; } = null!;
    
    [Parameter]
    public EventCallback<Product> OnAdd { get; set; }
    
    private async Task HandleClick()
    {
        await OnAdd.InvokeAsync(Product);
    }
}
```

## Dependency Injection

**✅ CORRECT:** Constructor injection

```csharp
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    
    public AuthService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }
}

// In Program.cs
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
```

**❌ WRONG:** Service locator or static instantiation

```csharp
// Anti-pattern 1: Service locator
var service = ServiceLocator.GetService<IAuthService>();

// Anti-pattern 2: Direct instantiation
var repo = new UserRepository();

// Anti-pattern 3: Static dependency
public static class AuthService { }
```

## Error Handling

**✅ CORRECT:** Explicit error handling

```csharp
try
{
    var user = await _userRepository.GetByIdAsync(userId);
    if (user is null)
        throw new ArgumentException($"User {userId} not found");
    
    return user;
}
catch (DbUpdateException ex)
{
    _logger.LogError(ex, "Database error while getting user {UserId}", userId);
    throw new ApplicationException("Unable to retrieve user. Please try again.", ex);
}
catch (Exception ex)
{
    _logger.LogError(ex, "Unexpected error while getting user {UserId}", userId);
    throw;
}
```

**❌ WRONG:** Silent failures or generic catches

```csharp
// Anti-pattern 1: Silent failure
try { var user = await repo.GetByIdAsync(id); }
catch { }

// Anti-pattern 2: Swallowing exceptions
public void ProcessUser()
{
    try
    {
        // Something
    }
    catch (Exception) // Bad: loses error context
    {
        return;
    }
}
```

## Validation

**✅ CORRECT:** Use DataAnnotations

```csharp
public record LoginRequest(
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Must be a valid email")]
    string Email,
    
    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must be 8+ characters")]
    string Password
);
```

## Code Review Checklist

Before committing, verify:

- [ ] Naming conventions followed (PascalCase, camelCase, UPPER_SNAKE)
- [ ] All public APIs documented (/// comments)
- [ ] No TODO comments left in code
- [ ] All async operations use async/await
- [ ] Null checks use `is null` / `is not null`
- [ ] No hardcoded strings (use constants/configuration)
- [ ] Error handling present for I/O operations
- [ ] Unit tests for all public methods
- [ ] Tests pass: `dotnet test`
- [ ] No compiler warnings: `dotnet build`
