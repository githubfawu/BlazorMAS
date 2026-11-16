using Microsoft.VisualStudio.TestTools.UnitTesting;
using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public class CounterResetTests : BunitContext
{
    [TestMethod]
    public void Counter_UC03_Reset_FromFive_ShowsZero()
    {
        // Arrange
        var cut = Render<Counter>(parameters => parameters
            .Add(p => p.InitialCount, 0));

        // Click "Click me" five times to get to count 5
        var incrementButton = cut.Find(".btn-primary");
        for (int i = 0; i < 5; i++)
        {
            incrementButton.Click();
        }

        // Find the reset button
        var resetButton = cut.Find(".btn-outline-danger");

        // Act
        resetButton.Click();

        // Assert
        var statusElement = cut.Find("p[role=status]");
        Assert.Contains("Current count: 0", statusElement.TextContent);
    }

    [TestMethod]
    public void Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled()
    {
        // Arrange
        var cut = Render<Counter>(parameters => parameters
            .Add(p => p.InitialCount, 0));

        // Find the reset button
        var resetButton = cut.Find(".btn-outline-danger");

        // Act & Assert
        Assert.IsTrue(resetButton.HasAttribute("disabled"));
    }

    [TestMethod]
    public void Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled()
    {
        // Arrange
        var cut = Render<Counter>(parameters => parameters
            .Add(p => p.InitialCount, 0));

        // Click "Click me" five times to get to count 5
        var incrementButton = cut.Find(".btn-primary");
        for (int i = 0; i < 5; i++)
        {
            incrementButton.Click();
        }

        // Find the reset button and click it
        var resetButton = cut.Find(".btn-outline-danger");
        resetButton.Click();

        // Act - Find both buttons after reset
        var decrementButton = cut.Find(".btn-secondary");
        var resetButtonAfterReset = cut.Find(".btn-outline-danger");

        // Assert - Both buttons should be disabled
        Assert.IsTrue(decrementButton.HasAttribute("disabled"));
        Assert.IsTrue(resetButtonAfterReset.HasAttribute("disabled"));
    }
}