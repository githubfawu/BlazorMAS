using Bunit;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages
{
    [TestClass]
    public class CounterDecrementTests : BunitContext
    {
        [TestMethod]
        public void Counter_UC02_Decrement_FromTwo_ShowsOne()
        {
            // Arrange
            var counter = Render<Counter>();
            
            // Act - Increment twice to get to 2
            var incrementButton = counter.Find("button.btn-primary");
            incrementButton.Click();
            incrementButton.Click();
            
            // Act - Decrement once
            var decrementButton = counter.Find("button.btn-secondary");
            decrementButton.Click();
            
            // Assert
            var countText = counter.Find("p[role='status']").TextContent;
            Assert.AreEqual("Current count: 1", countText);
        }

        [TestMethod]
        public void Counter_EC02a_WhenCountIsZero_DecrementButtonIsDisabled()
        {
            // Arrange
            var counter = Render<Counter>();
            
            // Act & Assert
            var decrementButton = counter.Find("button.btn-secondary");
            Assert.IsTrue(decrementButton.HasAttribute("disabled"));
        }

        [TestMethod]
        public void Counter_EC02b_AfterDecrementToZero_DecrementButtonBecomesDisabled()
        {
            // Arrange
            var counter = Render<Counter>();
            
            // Act - Increment to 1
            var incrementButton = counter.Find("button.btn-primary");
            incrementButton.Click();
            
            // Act - Decrement to 0
            var decrementButton = counter.Find("button.btn-secondary");
            decrementButton.Click();
            
            // Assert
            Assert.IsTrue(decrementButton.HasAttribute("disabled"));
        }
    }
}