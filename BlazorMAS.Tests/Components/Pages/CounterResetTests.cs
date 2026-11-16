using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class CounterResetTests : BunitContext
{
    private const string CountPrefix = "Current count: ";

    // UC-03: Happy path — clicking "Reset" sets Count to 0
    [TestMethod]
    public void Counter_UC03_Reset_FromFive_ShowsZero()
    {
        // Arrange
        var cut = Render<Counter>();
        var status = cut.Find("p[role=status]");
        var increment = cut.Find("button.btn-primary");
        var reset = cut.Find("button.btn-outline-danger");
        for (var i = 0; i < 5; i++)
        {
            increment.Click();
        }
        Assert.AreEqual($"{CountPrefix}5", status.TextContent.Trim());

        // Act
        reset.Click();

        // Assert
        Assert.AreEqual($"{CountPrefix}0", status.TextContent.Trim());
    }

    // EC-03a: At Count == 0 the "Reset" button is disabled
    [TestMethod]
    public void Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled()
    {
        // Arrange
        var cut = Render<Counter>();
        var button = cut.Find("button.btn-outline-danger");

        // Act
        var isDisabled = button.HasAttribute("disabled");

        // Assert
        Assert.IsTrue(isDisabled);
        Assert.AreEqual($"{CountPrefix}0", cut.Find("p[role=status]").TextContent.Trim());
    }

    // EC-03b: After Reset, Count is 0 and "Decrement" and "Reset" buttons are disabled
    [TestMethod]
    public void Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled()
    {
        // Arrange
        var cut = Render<Counter>();
        var decrement = cut.Find("button.btn-secondary");
        var reset = cut.Find("button.btn-outline-danger");
        cut.Find("button.btn-primary").Click();
        Assert.IsFalse(decrement.HasAttribute("disabled"));
        Assert.IsFalse(reset.HasAttribute("disabled"));

        // Act
        reset.Click();

        // Assert
        Assert.IsTrue(decrement.HasAttribute("disabled"));
        Assert.IsTrue(reset.HasAttribute("disabled"));
        Assert.AreEqual($"{CountPrefix}0", cut.Find("p[role=status]").TextContent.Trim());
    }
}
