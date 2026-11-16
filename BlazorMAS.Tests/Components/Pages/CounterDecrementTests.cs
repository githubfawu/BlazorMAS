using Microsoft.VisualStudio.TestTools.UnitTesting;
using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public class CounterDecrementTests : BunitContext
{
    [TestMethod]
    public void Counter_UC02_Decrement_FromTwo_ShowsOne()
    {
        // Arrange
        var cut = Render<Counter>(parameters => parameters
            .Add(p => p.InitialCount, 2));

        // Act
        var button = cut.Find(".btn-secondary");
        button.Click();

        // Assert
        var statusElement = cut.Find("p[role=status]");
        Assert.Contains("Current count: 1", statusElement.TextContent);
    }

    [TestMethod]
    public void Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled()
    {
        // Arrange
        var cut = Render<Counter>(parameters => parameters
            .Add(p => p.InitialCount, 0));

        // Act
        var button = cut.Find(".btn-secondary");
        button.Click();

        // Assert
        Assert.IsTrue(button.HasAttribute("disabled"));
        Assert.AreEqual("Current count: 0", cut.Find("p[role=status]").TextContent.Trim());
    }

    [TestMethod]
    public void Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled()
    {
        // Arrange
        var cut = Render<Counter>(parameters => parameters
            .Add(p => p.InitialCount, 2));

        // Act - Decrement from 2 to 1
        var button = cut.Find(".btn-secondary");
        button.Click();

        // Assert - Button should not be disabled yet
        Assert.IsFalse(button.HasAttribute("disabled"));

        // Act - Decrement from 1 to 0
        button.Click();

        // Assert - Button should now be disabled
        Assert.IsTrue(button.HasAttribute("disabled"));
    }
}