using BlazorMAS.Components.Pages;
using Bunit;

namespace BlazorMAS.Tests.Components.Pages;

/// <summary>
/// bUnit component tests for UC-02 Decrement on the Counter page
/// (slice S02-decrement-count, decisions 5-6: Count = 2 reached by clicking
/// "Click me" twice, button located by CSS class, Count read from p[role=status]).
/// </summary>
[TestClass]
public sealed class CounterDecrementTests : BunitContext
{
	// UC-02: Happy path — from Count = 2, clicking "Decrement" shows 1.
	[TestMethod]
	public void Counter_UC02_Decrement_FromTwo_ShowsOne()
	{
		// Arrange: reach Count = 2 by clicking "Click me" twice (decision 5).
		var cut = Render<Counter>();
		var incrementButton = cut.Find("button.btn-primary");
		incrementButton.Click();
		incrementButton.Click();
		Assert.AreEqual("Current count: 2", cut.Find("p[role=status]").TextContent);

		// Act
		cut.Find("button.btn-secondary").Click();

		// Assert
		Assert.AreEqual("Current count: 1", cut.Find("p[role=status]").TextContent);
	}

	// EC-02a: At Count == 0 the "Decrement" button is disabled and Count cannot go negative.
	[TestMethod]
	public void Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled()
	{
		// Arrange
		var cut = Render<Counter>();

		// Act
		var button = cut.Find("button.btn-secondary");

		// Assert: button is disabled and Count stays at 0 (no negative value, decision 3)
		Assert.IsTrue(button.HasAttribute("disabled"), "The Decrement button must be disabled at 0.");
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}

	// EC-02b: After a Decrement brings Count to 0, the "Decrement" button becomes disabled immediately.
	[TestMethod]
	public void Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled()
	{
		// Arrange: reach Count = 1 by clicking "Click me" once (decision 5).
		var cut = Render<Counter>();
		cut.Find("button.btn-primary").Click();
		Assert.AreEqual("Current count: 1", cut.Find("p[role=status]").TextContent);
		Assert.IsFalse(cut.Find("button.btn-secondary").HasAttribute("disabled"),
			"The Decrement button must be enabled at Count = 1.");

		// Act
		cut.Find("button.btn-secondary").Click();

		// Assert: Count is 0 and the button is disabled immediately
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
		Assert.IsTrue(cut.Find("button.btn-secondary").HasAttribute("disabled"),
			"The Decrement button must become disabled as soon as Count reaches 0.");
	}
}
