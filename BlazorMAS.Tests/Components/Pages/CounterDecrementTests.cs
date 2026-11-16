using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class CounterDecrementTests : BunitContext
{
    private const string CountPrefix = "Current count: ";

    // UC-02: Happy path — clicking "Decrement" lowers Count by 1
    [TestMethod]
    public void Counter_UC02_Decrement_FromTwo_ShowsOne()
    {
        // Arrange
        var cut = Render<Counter>();
        var status = cut.Find("p[role=status]");
        var increment = cut.Find("button.btn-primary");
        var decrement = cut.Find("button.btn-secondary");
        increment.Click();
        increment.Click();
        Assert.AreEqual($"{CountPrefix}2", status.TextContent.Trim());

        // Act
        decrement.Click();

        // Assert
        Assert.AreEqual($"{CountPrefix}1", status.TextContent.Trim());
    }

    // EC-02a: At Count == 0 the "Decrement" button is disabled; Count cannot become negative
    [TestMethod]
    public void Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled()
    {
        // Arrange
        var cut = Render<Counter>();
        var button = cut.Find("button.btn-secondary");

        // Act
        var isDisabled = button.HasAttribute("disabled");

        // Assert
        Assert.IsTrue(isDisabled);
        Assert.AreEqual($"{CountPrefix}0", cut.Find("p[role=status]").TextContent.Trim());
    }

    // EC-02b: Decrement brings Count to 0 — the "Decrement" button becomes disabled immediately
    [TestMethod]
    public void Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled()
    {
        // Arrange
        var cut = Render<Counter>();
        var decrement = cut.Find("button.btn-secondary");
        cut.Find("button.btn-primary").Click();
        Assert.IsFalse(decrement.HasAttribute("disabled"));

        // Act
        decrement.Click();

        // Assert
        Assert.IsTrue(decrement.HasAttribute("disabled"));
        Assert.AreEqual($"{CountPrefix}0", cut.Find("p[role=status]").TextContent.Trim());
    }
}
