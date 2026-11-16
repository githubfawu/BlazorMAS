using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class CounterResetTests : BunitContext
{
	[TestMethod]
	public void Counter_UC03_Reset_FromFive_ShowsZero()
	{
		// Arrange
		var cut = Render<Counter>();
		for (var i = 0; i < 5; i++)
		{
			cut.Find("button.btn-primary").Click();
		}
		Assert.AreEqual("Current count: 5", cut.Find("p[role=status]").TextContent);

		// Act
		cut.Find("button.btn-outline-danger").Click();

		// Assert
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}

	[TestMethod]
	public void Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled()
	{
		// Arrange & Act
		var cut = Render<Counter>();

		// Assert
		Assert.IsTrue(cut.Find("button.btn-outline-danger").HasAttribute("disabled"));
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}

	[TestMethod]
	public void Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled()
	{
		// Arrange
		var cut = Render<Counter>();
		for (var i = 0; i < 5; i++)
		{
			cut.Find("button.btn-primary").Click();
		}
		Assert.IsFalse(cut.Find("button.btn-secondary").HasAttribute("disabled"));
		Assert.IsFalse(cut.Find("button.btn-outline-danger").HasAttribute("disabled"));

		// Act
		cut.Find("button.btn-outline-danger").Click();

		// Assert
		Assert.IsTrue(cut.Find("button.btn-secondary").HasAttribute("disabled"));
		Assert.IsTrue(cut.Find("button.btn-outline-danger").HasAttribute("disabled"));
		Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent);
	}
}
