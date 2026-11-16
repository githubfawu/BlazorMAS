using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class CounterIncrementTests : BunitContext
{
	// UC-01: Happy path — clicking "Click me" raises Count by 1
	[TestMethod]
	public void Counter_UC01_Increment_FromZero_ShowsOne()
	{
		// Arrange
		var cut = Render<Counter>();

		// Act
		cut.Find("button.btn-primary").Click();

		// Assert
		Assert.AreEqual("Current count: 1", cut.Find("p[role=status]").TextContent.Trim());
	}

	// EC-01a: At int.MaxValue the "Click me" button is disabled (no overflow)
	[TestMethod]
	public void Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled()
	{
		// Arrange
		var cut = Render<Counter>(parameters => parameters.Add(p => p.InitialCount, int.MaxValue));

		// Act
		var button = cut.Find("button.btn-primary");

		// Assert
		Assert.IsTrue(button.HasAttribute("disabled"));
	}

	// EC-01b: A negative InitialCount is clamped so Count starts at 0
	[TestMethod]
	public void Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero()
	{
		// Arrange
		var cut = Render<Counter>(parameters => parameters.Add(p => p.InitialCount, -5));

		// Act
		var text = cut.Find("p[role=status]").TextContent.Trim();

		// Assert
		Assert.AreEqual("Current count: 0", text);
	}
}
