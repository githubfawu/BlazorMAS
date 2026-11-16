using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class CounterResetTests : BunitContext
{
	// UC-03: Happy path — clicking "Reset" sets Count to 0
	[TestMethod]
	public void Counter_UC03_Reset_FromFive_ShowsZero()
	{
		// Arrange
		var cut = Render<Counter>();
		for (var i = 0; i < 5; i++)
		{
			cut.Find("button.btn-primary").Click();
		}

		// Act
		cut.Find("button.btn-outline-danger").Click();

		// Assert
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent.Trim());
	}

	// EC-03a: At Count == 0 the "Reset" button is disabled
	[TestMethod]
	public void Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled()
	{
		// Arrange
		var cut = Render<Counter>();

		// Act
		var button = cut.Find("button.btn-outline-danger");

		// Assert
		Assert.IsTrue(button.HasAttribute("disabled"));
	}

	// EC-03b: After Reset, "Decrement" and "Reset" buttons are disabled
	[TestMethod]
	public void Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled()
	{
		// Arrange
		var cut = Render<Counter>();
		cut.Find("button.btn-primary").Click();

		// Act
		cut.Find("button.btn-outline-danger").Click();

		// Assert
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent.Trim());
		Assert.IsTrue(cut.Find("button.btn-secondary").HasAttribute("disabled"));
		Assert.IsTrue(cut.Find("button.btn-outline-danger").HasAttribute("disabled"));
	}
}
