using Bunit;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages;

[TestClass]
public sealed class CounterIncrementTests : BunitContext
{
    private const string CountPrefix = "Current count: ";

    // UC-01: Happy path — clicking "Click me" raises Count by 1
    [TestMethod]
    public void Counter_UC01_Increment_FromZero_ShowsOne()
    {
        // Arrange
        var cut = Render<Counter>();
        var status = cut.Find("p[role=status]");
        var button = cut.Find("button.btn-primary");
        Assert.AreEqual($"{CountPrefix}0", status.TextContent.Trim());

        // Act
        button.Click();

        // Assert
        Assert.AreEqual($"{CountPrefix}1", status.TextContent.Trim());
    }

    // EC-01a: At int.MaxValue the "Click me" button is disabled; no overflow
    [TestMethod]
    public void Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled()
    {
        // Arrange
        var cut = Render<Counter>(p => p.Add(c => c.InitialCount, int.MaxValue));
        var button = cut.Find("button.btn-primary");

        // Act
        var isDisabled = button.HasAttribute("disabled");

        // Assert
        Assert.IsTrue(isDisabled);
        Assert.AreEqual($"{CountPrefix}{int.MaxValue}", cut.Find("p[role=status]").TextContent.Trim());
    }

    // EC-01b: A negative InitialCount is clamped to 0
    [TestMethod]
    public void Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero()
    {
        // Arrange
        var cut = Render<Counter>(p => p.Add(c => c.InitialCount, -5));

        // Act
        var text = cut.Find("p[role=status]").TextContent.Trim();

        // Assert
        Assert.AreEqual($"{CountPrefix}0", text);
    }
}
