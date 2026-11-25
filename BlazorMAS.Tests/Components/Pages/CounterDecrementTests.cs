using BlazorMAS.Components.Pages;
using Bunit;

namespace BlazorMAS.Tests.Components.Pages;

/// <summary>
/// Component tests for S02-decrement-count (UC-02, EC-02a, EC-02b) against
/// <see cref="Counter"/> using bUnit 2 (<see cref="BunitContext"/>).
/// Locates the Decrement button by CSS class (decision 6) and reaches Count = 2
/// by clicking "Click me" twice — not via <c>InitialCount</c> (decision 5).
/// </summary>
[TestClass]
public sealed class CounterDecrementTests
{
	private const string StatusSelector = "p[role=status]";

	private const string IncrementButtonSelector = "button.btn-primary";

	private const string DecrementButtonSelector = "button.btn-secondary";

	// UC-02: Happy path — from Count 2, clicking "Decrement" shows Count 1.
	[TestMethod]
	public void Counter_UC02_Decrement_FromTwo_ShowsOne()
	{
		// Arrange — reach Count 2 by clicking "Click me" twice (decision 5).
		using var ctx = new BunitContext();
		var cut = ctx.Render<Counter>();
		cut.Find(IncrementButtonSelector).Click();
		cut.Find(IncrementButtonSelector).Click();
		Assert.AreEqual("Current count: 2", cut.Find(StatusSelector).TextContent);

		// Act
		cut.Find(DecrementButtonSelector).Click();

		// Assert
		Assert.AreEqual("Current count: 1", cut.Find(StatusSelector).TextContent);
	}

	// EC-02a: Count == 0 — the Decrement button is disabled and Count cannot become negative.
	[TestMethod]
	public void Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled()
	{
		// Arrange — Count starts at 0.
		using var ctx = new BunitContext();
		var cut = ctx.Render<Counter>();
		var button = cut.Find(DecrementButtonSelector);

		// Act & Assert — button is disabled (EC-02a)
		Assert.IsTrue(button.HasAttribute("disabled"), "Expected the Decrement button to be disabled at 0.");

		// ...and the code guard holds even if the click event fires anyway (decision 3): Count stays 0.
		button.Click();
		Assert.AreEqual("Current count: 0", cut.Find(StatusSelector).TextContent);
	}

	// EC-02b: Decrement brings Count to 0 — the Decrement button becomes disabled immediately.
	[TestMethod]
	public void Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled()
	{
		// Arrange — reach Count 2 by clicking "Click me" twice (decision 5).
		using var ctx = new BunitContext();
		var cut = ctx.Render<Counter>();
		cut.Find(IncrementButtonSelector).Click();
		cut.Find(IncrementButtonSelector).Click();
		Assert.AreEqual("Current count: 2", cut.Find(StatusSelector).TextContent);

		// Act — decrement twice to reach 0.
		cut.Find(DecrementButtonSelector).Click();
		cut.Find(DecrementButtonSelector).Click();

		// Assert — Count is 0 and the Decrement button is disabled immediately (EC-02b).
		Assert.AreEqual("Current count: 0", cut.Find(StatusSelector).TextContent);
		Assert.IsTrue(cut.Find(DecrementButtonSelector).HasAttribute("disabled"),
			"Expected the Decrement button to become disabled once Count reached 0.");
	}
}
