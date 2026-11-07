---
name: csharp-blazor
description: "C# & Blazor Coding Standards Skill: Best practices for modern C# (14+), async patterns, dependency injection, Blazor components, and clean architecture."
license: MIT
metadata:
  version: 1.0.0
  author: Orchestrator Team
  purpose: "C# coding standards for Blazor projects"
---

# C# & Blazor Coding Standards Skill

## Purpose

Ensure consistent, high-quality C# code across all Blazor slices. Cover:
- Modern C# features (14+)
- Async/await patterns
- Dependency injection
- Null safety
- Clean architecture
- Blazor component best practices

## C# Modern Features

### Async/Await (Required for All I/O)

```csharp
// ✅ CORRECT: Async all the way
public async Task<User?> GetUserAsync(int id)
{
    return await _userRepository.GetByIdAsync(id);
}

// ❌ WRONG: Blocking call
public User? GetUser(int id)
{
    return _userRepository.GetById(id); // Don't block
}

// ❌ WRONG: Fire and forget
#pragma warning disable CS4014
GetUserAsync(id); // Without await
#pragma warning restore CS4014
```

### Null Safety

```csharp
// ✅ CORRECT: Use 'is null' / 'is not null'
if (user is null)
    throw new ArgumentNullException(nameof(user));

if (email is not null)
    await SendEmailAsync(email);

// ❌ WRONG: Old style
if (user == null) { }
if (email != null) { }
```

### Pattern Matching & Switch Expressions

```csharp
// ✅ CORRECT: Switch expression
public string GetStatus(User user) => user.IsActive switch
{
    true when user.SubscriptionExpired => "Expired",
    true => "Active",
    false => "Inactive"
};

// ❌ WRONG: Traditional switch
switch (user.IsActive)
{
    case true:
        // ...
        break;
    case false:
        // ...
        break;
}
```

### Records for DTOs

```csharp
// ✅ CORRECT: Use records for immutable data
public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, DateTime ExpiresAt, bool Success);

// ❌ WRONG: Mutable classes for DTOs
public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}
```

### nameof Instead of String Literals

```csharp
// ✅ CORRECT
throw new ArgumentNullException(nameof(user));
_logger.LogError("User {UserEmail} not found", nameof(user));

// ❌ WRONG
throw new ArgumentNullException("user");
_logger.LogError("User not found");
```

## Dependency Injection

### Service Registration (Program.cs)

```csharp
// ✅ CORRECT: Register services with DI container
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// Services are available to all components via @inject
```

### Constructor Injection

```csharp
// ✅ CORRECT: Constructor injection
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

// ❌ WRONG: Service locator pattern
public class AuthService
{
    public void Login(string email)
    {
        var repo = ServiceLocator.Resolve<IUserRepository>(); // Anti-pattern
    }
}
```

## Blazor Component Best Practices

### Component Structure

```csharp
@page "/login"
@inject IAuthService AuthService
@inject NavigationManager NavManager
@using YourNamespace.Models

<PageTitle>Login</PageTitle>

<div class="login-container">
    <h1>Sign In</h1>
    
    @if (!string.IsNullOrEmpty(_errorMessage))
    {
        <div class="alert alert-danger">@_errorMessage</div>
    }
    
    <EditForm Model="@_loginForm" OnValidSubmit="@HandleLoginAsync">
        <DataAnnotationsValidator />
        <ValidationSummary />
        
        <div class="form-group">
            <label>Email</label>
            <InputText class="form-control" @bind-Value="_loginForm.Email" />
        </div>
        
        <div class="form-group">
            <label>Password</label>
            <InputText type="password" class="form-control" @bind-Value="_loginForm.Password" />
        </div>
        
        <button type="submit" class="btn btn-primary" disabled="@_isLoading">
            @(_isLoading ? "Signing in..." : "Sign In")
        </button>
    </EditForm>
</div>

@code {
    private LoginRequest _loginForm = new();
    private string _errorMessage = string.Empty;
    private bool _isLoading = false;
    
    private async Task HandleLoginAsync()
    {
        _isLoading = true;
        _errorMessage = string.Empty;
        
        try
        {
            var result = await AuthService.LoginAsync(_loginForm);
            
            if (result.Success)
            {
                NavManager.NavigateTo("/dashboard", replace: true);
            }
            else
            {
                _errorMessage = result.Message ?? "Login failed. Please try again.";
            }
        }
        catch (Exception ex)
        {
            _errorMessage = "An error occurred. Please try again later.";
            // Log exception
        }
        finally
        {
            _isLoading = false;
        }
    }
}
```

### Validation with DataAnnotations

```csharp
// ✅ CORRECT: Use DataAnnotations
public record LoginRequest(
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    string Email,
    
    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    string Password
);
```

### Child Components

```csharp
// Parent component
<ProductCard Product="@product" OnAdd="@HandleAddToCart" />

// Child component: ProductCard.razor
@using YourNamespace.Models

<div class="card">
    <img src="@Product.ImageUrl" alt="@Product.Name" />
    <h3>@Product.Name</h3>
    <p>@Product.Description</p>
    <p class="price">$@Product.Price.ToString("F2")</p>
    <button @onclick="@HandleClick" class="btn btn-primary">Add to Cart</button>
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

## Service Layer Patterns

### Repository Pattern

```csharp
// ✅ CORRECT: Repository abstraction
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User> CreateAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(int id);
}

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    
    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }
    
    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}
```

### Service with Business Logic

```csharp
public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    
    public AuthService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }
    
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        
        if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
        {
            return new LoginResponse(string.Empty, DateTime.MinValue, false);
        }
        
        var token = await _tokenService.GenerateTokenAsync(user);
        return new LoginResponse(token, DateTime.UtcNow.AddHours(1), true);
    }
    
    public async Task<(bool Success, string Message)> RegisterAsync(RegisterRequest request)
    {
        var existingUser = await _userRepository.GetByEmailAsync(request.Email);
        if (existingUser is not null)
        {
            return (false, "Email already registered");
        }
        
        var user = new User
        {
            Email = request.Email,
            PasswordHash = HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };
        
        await _userRepository.CreateAsync(user);
        return (true, "Registration successful");
    }
    
    private bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
    
    private string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}
```

## Code Organization

```
Project/
├── Models/
│   ├── User.cs
│   ├── Product.cs
│   └── Requests/
│       ├── LoginRequest.cs
│       └── RegisterRequest.cs
├── Services/
│   ├── IUserRepository.cs
│   ├── UserRepository.cs
│   ├── IAuthService.cs
│   └── AuthService.cs
├── Components/
│   ├── Pages/
│   │   ├── LoginPage.razor
│   │   └── Dashboard.razor
│   └── Shared/
│       └── ProductCard.razor
└── Tests/
    ├── Services/
    │   ├── AuthServiceTests.cs
    │   └── UserRepositoryTests.cs
    └── Components/
        └── LoginPageTests.cs
```

## Naming Conventions

| Element | Convention | Example |
|---------|-----------|---------|
| Classes | PascalCase | `LoginService`, `UserRepository` |
| Interfaces | PascalCase + I prefix | `IAuthService`, `IUserRepository` |
| Methods | PascalCase | `LoginAsync()`, `GetUserById()` |
| Properties | PascalCase | `FirstName`, `CreatedAt` |
| Private fields | camelCase + `_` | `_userRepository`, `_tokenService` |
| Local variables | camelCase | `user`, `loginRequest` |
| Constants | UPPER_SNAKE_CASE | `MAX_RETRY_COUNT`, `DEFAULT_TIMEOUT` |

## Comments

```csharp
// ✅ CORRECT: Comment WHY, not WHAT
public async Task<User?> GetByEmailAsync(string email)
{
    // Use FirstOrDefault because email should be unique (enforced by DB constraint),
    // so we want null if not found (not exception)
    return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
}

// ❌ WRONG: Comment WHAT (obvious from code)
// Get user by email
public async Task<User?> GetByEmailAsync(string email)
{
    return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
}
```
