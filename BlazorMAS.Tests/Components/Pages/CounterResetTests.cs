using Bunit;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages
{
    [TestClass]
    public class CounterResetTests : BunitContext
    {
        [TestMethod]
        public void Counter_UC03_Reset_FromFive_ShowsZero()
        {
            // Arrange
            var counter = Render<Counter>();
            
            // Act - Increment five times to get to 5
            var incrementButton = counter.Find("button.btn-primary");
            incrementButton.Click();
            incrementButton.Click();
            incrementButton.Click();
            incrementButton.Click();
            incrementButton.Click();
            
            // Act - Reset
            var resetButton = counter.Find("button.btn-outline-danger");
            resetButton.Click();
            
            // Assert
            var countText = counter.Find("p[role='status']").TextContent;
            Assert.AreEqual("Current count: 0", countText);
        }

        [TestMethod]
        public void Counter_EC03a_WhenCountIsZero_ResetButtonIsDisabled()
        {
            // Arrange
            var counter = Render<Counter>();
            
            // Act & Assert
            var resetButton = counter.Find("button.btn-outline-danger");
            Assert.IsTrue(resetButton.HasAttribute("disabled"));
        }

        [TestMethod]
        public void Counter_EC03b_AfterReset_DecrementAndResetButtonsAreDisabled()
        {
            // Arrange
            var counter = Render<Counter>();
            
            // Act - Increment to 1
            var incrementButton = counter.Find("button.btn-primary");
            incrementButton.Click();
            
            // Act - Reset to 0
            var resetButton = counter.Find("button.btn-outline-danger");
            resetButton.Click();
            
            // Assert
            var decrementButton = counter.Find("button.btn-secondary");
            var resetButtonAfterReset = counter.Find("button.btn-outline-danger");
            
            Assert.IsTrue(decrementButton.HasAttribute("disabled"));
            Assert.IsTrue(resetButtonAfterReset.HasAttribute("disabled"));
        }
    }
}