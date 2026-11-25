using BlazorMAS.Components.Pages;
using Bunit;

namespace BlazorMAS.Tests.Components.Pages;

/// <summary>
/// Component tests for S01-increment-count (UC-01, EC-01a, EC-01b) against
/// <see cref="Counter"/> using bUnit 2 (<see cref="BunitContext"/>).
/// Locates the Increment button by CSS class and reads Count from <c>p[role=status]</c> (decision 6).
/// </summary>
[TestClass]
public sealed class CounterIncrementTests
{
	private const string StatusSelector = "p[role=status]";

	private const string IncrementButtonSelector = "button.btn-primary";

	// UC-01: Happy path — clicking "Click me" from Count 0 shows Count 1.
	[TestMethod]
	public void Counter_UC01_Increment_FromZero_ShowsOne()
	{
		// Arrange
		using var ctx = new BunitContext();
		var cut = ctx.Render<Counter>();
		var button = cut.Find(IncrementButtonSelector);

		// Act
		button.Click();

		// Assert
		Assert.AreEqual("Current count: 1", cut.Find(StatusSelector).TextContent);
	}

	// EC-01a: Count == int.MaxValue — the Increment button is disabled and no overflow occurs.
	[TestMethod]
	public void Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled()
	{
		// Arrange
		using var ctx = new BunitContext();
		var cut = ctx.Render<Counter>(c => c.Add(p => p.InitialCount, int.MaxValue));
		var button = cut.Find(IncrementButtonSelector);

		// Act & Assert — button is disabled (EC-01a)
		Assert.IsTrue(button.HasAttribute("disabled"), "Expected the Increment button to be disabled at int.MaxValue.");

		// ...and the code guard holds even if the click event fires anyway (decision 3): no overflow.
		button.Click();
		Assert.AreEqual($"Current count: {int.MaxValue}", cut.Find(StatusSelector).TextContent);
	}

	// EC-01b: InitialCount < 0 — Count starts at 0 (clamped, decision 2).
	[TestMethod]
	public void Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero()
	{
		// Arrange
		using var ctx = new BunitContext();

		// Act
		var cut = ctx.Render<Counter>(c => c.Add(p => p.InitialCount, -5));

		// Assert
		Assert.AreEqual("Current count: 0", cut.Find(StatusSelector).TextContent);
	}
}
