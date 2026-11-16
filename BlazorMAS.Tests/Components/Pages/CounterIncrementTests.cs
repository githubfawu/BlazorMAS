using BlazorMAS.Components.Pages;
using Bunit;

namespace BlazorMAS.Tests.Components.Pages;

/// <summary>
/// bUnit component tests for UC-01 Increment on the Counter page
/// (slice S01-increment-count, decisions 5-6: BunitContext / Render&lt;Counter&gt;,
/// button located by CSS class, Count read from p[role=status]).
/// </summary>
[TestClass]
public sealed class CounterIncrementTests : BunitContext
{
	// UC-01: Happy path — clicking "Click me" raises the displayed Count by 1.
	[TestMethod]
	public void Counter_UC01_Increment_FromZero_ShowsOne()
	{
		// Arrange
		var cut = Render<Counter>();
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);

		// Act
		cut.Find("button.btn-primary").Click();

		// Assert
		Assert.AreEqual("Current count: 1", cut.Find("p[role=status]").TextContent);
	}

	// EC-01a: At Count == int.MaxValue the "Click me" button is disabled and no overflow occurs.
	[TestMethod]
	public void Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled()
	{
		// Arrange
		var cut = Render<Counter>(ps => ps.Add(c => c.InitialCount, int.MaxValue));

		// Act
		var button = cut.Find("button.btn-primary");

		// Assert: button is disabled and Count stays at int.MaxValue (no overflow)
		Assert.IsTrue(button.HasAttribute("disabled"), "The Increment button must be disabled at int.MaxValue.");
		Assert.AreEqual($"Current count: {int.MaxValue}", cut.Find("p[role=status]").TextContent);
	}

	// EC-01b: A negative InitialCount is clamped — Count starts at 0.
	[TestMethod]
	public void Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero()
	{
		// Arrange & Act
		var cut = Render<Counter>(ps => ps.Add(c => c.InitialCount, -5));

		// Assert
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}
}
