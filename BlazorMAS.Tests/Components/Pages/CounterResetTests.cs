using BlazorMAS.Components.Pages;
using Bunit;

namespace BlazorMAS.Tests.Components.Pages;

/// <summary>
/// Component tests for S03-reset-count (UC-03, EC-03a, EC-03b) against
/// <see cref="Counter"/> using bUnit 2 (<see cref="BunitContext"/>).
/// Locates the Reset button by CSS class (decision 6) and reaches Count = 5
/// by clicking "Click me" five times — not via <c>InitialCount</c> (decision 5).
/// </summary>
[TestClass]
public sealed class CounterResetTests
{
	private const string StatusSelector = "p[role=status]";

	private const string IncrementButtonSelector = "button.btn-primary";

	private const string DecrementButtonSelector = "button.btn-secondary";

	private const string ResetButtonSelector = "button.btn-outline-danger";

	// UC-03: Happy path — from Count 5, clicking "Reset" shows Count 0.
	[TestMethod]
	public void Counter_UC03_Reset_FromFive_ShowsZero()
	{
		// Arrange — reach Count 5 by clicking "Click me" five times (decision 5).
		using var ctx = new BunitContext();
		var cut = ctx.Render<Counter>();
		for (var i = 0; i < 5; i++)
		{
			cut.Find(IncrementButtonSelector).Click();
		}

		Assert.AreEqual("Current count: 5", cut.Find(StatusSelector).TextContent);

		// Act
		cut.Find(ResetButtonSelector).Click();

		// Assert
		Assert.AreEqual("Current count: 0", cut.Find(StatusSelector).TextContent);
	}

	// EC-03a: Count == 0 — the Reset button is disabled and Count stays 0.
	[TestMethod]
	public void Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled()
	{
		// Arrange — Count starts at 0.
		using var ctx = new BunitContext();
		var cut = ctx.Render<Counter>();
		var button = cut.Find(ResetButtonSelector);

		// Act & Assert — button is disabled (EC-03a)
		Assert.IsTrue(button.HasAttribute("disabled"), "Expected the Reset button to be disabled at 0.");

		// ...and the reset stays a no-op even if the click event fires anyway: Count stays 0.
		button.Click();
		Assert.AreEqual("Current count: 0", cut.Find(StatusSelector).TextContent);
	}

	// EC-03b: After Reset — Count is 0 and both "Decrement" and "Reset" are disabled.
	[TestMethod]
	public void Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled()
	{
		// Arrange — reach Count 5 by clicking "Click me" five times (decision 5).
		using var ctx = new BunitContext();
		var cut = ctx.Render<Counter>();
		for (var i = 0; i < 5; i++)
		{
			cut.Find(IncrementButtonSelector).Click();
		}

		Assert.AreEqual("Current count: 5", cut.Find(StatusSelector).TextContent);

		// Act
		cut.Find(ResetButtonSelector).Click();

		// Assert — Count is 0 and both buttons are disabled immediately (EC-03b).
		Assert.AreEqual("Current count: 0", cut.Find(StatusSelector).TextContent);
		Assert.IsTrue(cut.Find(DecrementButtonSelector).HasAttribute("disabled"),
			"Expected the Decrement button to be disabled after Reset.");
		Assert.IsTrue(cut.Find(ResetButtonSelector).HasAttribute("disabled"),
			"Expected the Reset button to be disabled after Reset.");
	}
}
