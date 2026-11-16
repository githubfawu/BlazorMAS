using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class CounterIncrementTests : BunitContext
{
	[TestMethod]
	public void Counter_UC01_Increment_FromZero_ShowsOne()
	{
		// Arrange
		var cut = Render<Counter>();

		// Act
		cut.Find("button.btn-primary").Click();

		// Assert
		Assert.AreEqual("Current count: 1", cut.Find("p[role=status]").TextContent);
	}

	[TestMethod]
	public void Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled()
	{
		// Arrange
		var cut = Render<Counter>(parameters => parameters.Add(p => p.InitialCount, int.MaxValue));

		// Act
		var button = cut.Find("button.btn-primary");

		// Assert
		Assert.IsTrue(button.HasAttribute("disabled"));
		Assert.AreEqual($"Current count: {int.MaxValue}", cut.Find("p[role=status]").TextContent);
	}

	[TestMethod]
	public void Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero()
	{
		// Arrange & Act
		var cut = Render<Counter>(parameters => parameters.Add(p => p.InitialCount, -5));

		// Assert
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}
}
