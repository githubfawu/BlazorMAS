using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class CounterDecrementTests : BunitContext
{
	// UC-02: Happy path — clicking "Decrement" lowers Count by 1
	[TestMethod]
	public void Counter_UC02_Decrement_FromTwo_ShowsOne()
	{
		// Arrange
		var cut = Render<Counter>();
		cut.Find("button.btn-primary").Click();
		cut.Find("button.btn-primary").Click();

		// Act
		cut.Find("button.btn-secondary").Click();

		// Assert
		Assert.AreEqual("Current count: 1", cut.Find("p[role=status]").TextContent.Trim());
	}

	// EC-02a: At Count == 0 the "Decrement" button is disabled (no negative count)
	[TestMethod]
	public void Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled()
	{
		// Arrange
		var cut = Render<Counter>();

		// Act
		var button = cut.Find("button.btn-secondary");

		// Assert
		Assert.IsTrue(button.HasAttribute("disabled"));
	}

	// EC-02b: Decrementing to 0 disables the "Decrement" button immediately
	[TestMethod]
	public void Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled()
	{
		// Arrange
		var cut = Render<Counter>();
		cut.Find("button.btn-primary").Click();

		// Act
		cut.Find("button.btn-secondary").Click();

		// Assert
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent.Trim());
		Assert.IsTrue(cut.Find("button.btn-secondary").HasAttribute("disabled"));
	}
}
