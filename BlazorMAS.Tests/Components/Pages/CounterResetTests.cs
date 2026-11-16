using BlazorMAS.Components.Pages;
using Bunit;

namespace BlazorMAS.Tests.Components.Pages;

/// <summary>
/// bUnit component tests for UC-03 Reset on the Counter page
/// (slice S03-reset-count, decisions 5-6: Count = 5 reached by clicking
/// "Click me" five times, buttons located by CSS class, Count read from p[role=status]).
/// </summary>
[TestClass]
public sealed class CounterResetTests : BunitContext
{
	// UC-03: Happy path — from Count = 5, clicking "Reset" shows 0.
	[TestMethod]
	public void Counter_UC03_Reset_FromFive_ShowsZero()
	{
		// Arrange: reach Count = 5 by clicking "Click me" five times (decision 5).
		var cut = Render<Counter>();
		var incrementButton = cut.Find("button.btn-primary");
		for (var i = 0; i < 5; i++)
		{
			incrementButton.Click();
		}

		Assert.AreEqual("Current count: 5", cut.Find("p[role=status]").TextContent);

		// Act
		cut.Find("button.btn-outline-danger").Click();

		// Assert
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}

	// EC-03a: At Count == 0 the "Reset" button is disabled.
	[TestMethod]
	public void Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled()
	{
		// Arrange
		var cut = Render<Counter>();

		// Act
		var button = cut.Find("button.btn-outline-danger");

		// Assert: button is disabled and Count stays at 0
		Assert.IsTrue(button.HasAttribute("disabled"), "The Reset button must be disabled at 0.");
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}

	// EC-03b: After Reset, Count is 0 and both "Decrement" and "Reset" are disabled.
	[TestMethod]
	public void Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled()
	{
		// Arrange: reach Count = 3 by clicking "Click me" three times (decision 5).
		var cut = Render<Counter>();
		var incrementButton = cut.Find("button.btn-primary");
		for (var i = 0; i < 3; i++)
		{
			incrementButton.Click();
		}

		Assert.AreEqual("Current count: 3", cut.Find("p[role=status]").TextContent);
		Assert.IsFalse(cut.Find("button.btn-secondary").HasAttribute("disabled"),
			"The Decrement button must be enabled at Count = 3.");
		Assert.IsFalse(cut.Find("button.btn-outline-danger").HasAttribute("disabled"),
			"The Reset button must be enabled at Count = 3.");

		// Act
		cut.Find("button.btn-outline-danger").Click();

		// Assert: Count is 0 and both buttons become disabled immediately
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
		Assert.IsTrue(cut.Find("button.btn-secondary").HasAttribute("disabled"),
			"The Decrement button must be disabled once Count reaches 0.");
		Assert.IsTrue(cut.Find("button.btn-outline-danger").HasAttribute("disabled"),
			"The Reset button must be disabled once Count reaches 0.");
	}
}
