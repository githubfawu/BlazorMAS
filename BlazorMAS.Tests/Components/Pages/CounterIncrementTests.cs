using Microsoft.VisualStudio.TestTools.UnitTesting;
using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public class CounterIncrementTests : BunitContext
{
    [TestMethod]
    public void Counter_UC01_Increment_FromZero_ShowsOne()
    {
        // Arrange
        var cut = Render<Counter>(parameters => parameters
            .Add(p => p.InitialCount, 0));

        // Act
        var button = cut.Find(".btn-primary");
        button.Click();

        // Assert
        var statusElement = cut.Find("p[role=status]");
        Assert.Contains("Current count: 1", statusElement.TextContent);
    }

    [TestMethod]
    public void Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled()
    {
        // Arrange
        var cut = Render<Counter>(parameters => parameters
            .Add(p => p.InitialCount, int.MaxValue));

        // Act
        var button = cut.Find(".btn-primary");

        // Assert
        Assert.IsTrue(button.HasAttribute("disabled"));
        
        // Act - Try to click the button to ensure it doesn't increment beyond max value
        button.Click();
        
        // Assert - Verify that the count hasn't changed and still shows max value
        var statusElement = cut.Find("p[role=status]");
        Assert.AreEqual($"Current count: {int.MaxValue}", statusElement.TextContent.Trim());
    }

    [TestMethod]
    public void Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero()
    {
        // Arrange
        var cut = Render<Counter>(parameters => parameters
            .Add(p => p.InitialCount, -5));

        // Act
        var statusElement = cut.Find("p[role=status]");

        // Assert
        Assert.Contains("Current count: 0", statusElement.TextContent);
    }
}