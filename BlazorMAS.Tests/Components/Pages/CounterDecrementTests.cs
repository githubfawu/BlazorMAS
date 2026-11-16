using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class CounterDecrementTests : BunitContext
{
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
		Assert.AreEqual("Current count: 1", cut.Find("p[role=status]").TextContent);
	}

	[TestMethod]
	public void Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled()
	{
		// Arrange & Act
		var cut = Render<Counter>();

		// Assert
		Assert.IsTrue(cut.Find("button.btn-secondary").HasAttribute("disabled"));
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}

	[TestMethod]
	public void Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled()
	{
		// Arrange
		var cut = Render<Counter>();
		cut.Find("button.btn-primary").Click();
		Assert.IsFalse(cut.Find("button.btn-secondary").HasAttribute("disabled"));

		// Act
		cut.Find("button.btn-secondary").Click();

		// Assert
		Assert.IsTrue(cut.Find("button.btn-secondary").HasAttribute("disabled"));
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}
}
