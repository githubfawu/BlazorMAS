# Layer: ui

Project: `MAS_BlazorWebApp/` — pages in `Components/Pages/`, reusable components in `Components/{Feature}/`.

- Inject Application service interfaces only — never `DbContext`, repositories or Domain types
- Page name = use case name; add a `Components/Layout/NavMenu.razor` entry if the page is user-navigable
- Interactive pages: `@rendermode InteractiveServer`
- Forms: `EditForm` + `DataAnnotationsValidator`; handle busy and error state
- `Program.cs`: `builder.Services.AddApplication();` and `builder.Services.AddInfrastructure(builder.Configuration);` (once)

```razor
@page "/orders/place"
@rendermode InteractiveServer
@inject IOrderService OrderService

<PageTitle>Place order</PageTitle>

<EditForm Model="_request" OnValidSubmit="PlaceOrderAsync" FormName="placeOrder">
	<DataAnnotationsValidator />
	<ValidationSummary />
	<InputNumber @bind-Value="_request.Quantity" class="form-control" />
	<button type="submit" class="btn btn-primary" disabled="@_busy">Place order</button>
</EditForm>
@if (_error is not null) { <div class="alert alert-danger">@_error</div> }

@code {
	private readonly PlaceOrderModel _request = new(); // UI form model with DataAnnotations, same folder
	private bool _busy;
	private string? _error;

	private async Task PlaceOrderAsync()
	{
		_busy = true;
		try { await OrderService.PlaceOrderAsync(new(_request.Quantity)); }
		catch (Exception ex) { _error = ex.Message; } // service errors (validation, domain rules)
		finally { _busy = false; }
	}
}
```

## Checklist (before reporting)
- [ ] State changes from timers or background callbacks go through `await InvokeAsync(StateHasChanged)` — never `StateHasChanged()` off the dispatcher
- [ ] Every new `[Parameter]` is set by the calling page/component
- [ ] A `CancellationTokenSource` is cancelled and disposed before it is replaced; `Dispose` never reads `.Token` of a disposed CTS
- [ ] A stale response is ignored (compare the CTS/request reference before applying the result)
- [ ] Error state and result state are independent: an error alert is shown even when old data stays visible (no `else if` hiding it)
- [ ] Numbers and dates are formatted with the culture named in the slice file
