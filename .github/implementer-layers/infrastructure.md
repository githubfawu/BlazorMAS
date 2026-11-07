# Layer: infrastructure

Project: `MAS_BlazorWebApp.Infrastructure/Persistence/` — references Application + Domain.

- EF Core with SQLite (`Microsoft.EntityFrameworkCore.Sqlite`), connection string `ConnectionStrings:DefaultConnection`
- One `IEntityTypeConfiguration<T>` per entity in `Persistence/Configurations/`
- Repositories implement the Application interfaces
- Prefer `IDbContextFactory<AppDbContext>` (Blazor Server circuits are long-lived)
- Register in `DependencyInjection.AddInfrastructure(this IServiceCollection services, IConfiguration configuration)`
- Schema change → name the migration in your report; never run `dotnet ef` yourself

```csharp
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
	public void Configure(EntityTypeBuilder<Order> builder)
	{
		builder.HasKey(x => x.Id);
		builder.OwnsOne(x => x.Quantity);
	}
}

public sealed class OrderRepository(IDbContextFactory<AppDbContext> factory) : IOrderRepository
{
	// one context per operation pair: create in AddAsync, save + dispose in SaveChangesAsync
}

// AppDbContext: public DbSet<Order> Orders => Set<Order>();
// OnModelCreating: modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
// DI: services.AddDbContextFactory<AppDbContext>(o => o.UseSqlite(configuration.GetConnectionString("DefaultConnection")));
```

## Checklist (before reporting)
- [ ] Every number in a URL and every parse uses `CultureInfo.InvariantCulture` (`ToString("0.####", CultureInfo.InvariantCulture)`, `TryParseExact`)
- [ ] User input in query strings is `Uri.EscapeDataString`-encoded
- [ ] HTTP error, timeout and missing/null JSON values map to the exception named in the slice file; "no results" returns an empty list, it does not throw
- [ ] Caller cancellation (`token.IsCancellationRequested`) is rethrown, not mapped to the domain exception
- [ ] JSON property names match the slice file exactly
- [ ] User input is never logged
