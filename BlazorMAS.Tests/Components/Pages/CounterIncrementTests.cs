using Bunit;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using BlazorMAS.Components.Pages;

namespace BlazorMAS.Tests.Components.Pages
{
    [TestClass]
    public class CounterIncrementTests : BunitContext
    {
        [TestMethod]
        public void Counter_UC01_Increment_FromZero_ShowsOne()
        {
            // Arrange
            var counter = Render<Counter>();
            
            // Act
            var button = counter.Find("button.btn-primary");
            button.Click();
            
            // Assert
            var countText = counter.Find("p[role='status']").TextContent;
            Assert.AreEqual("Current count: 1", countText);
        }

        [TestMethod]
        public void Counter_EC01a_WhenCountIsMaxValue_IncrementButtonIsDisabled()
        {
            // Arrange
            var counter = Render<Counter>(parameters => parameters.Add(p => p.InitialCount, int.MaxValue));
            
            // Act & Assert
            var button = counter.Find("button.btn-primary");
            Assert.IsTrue(button.HasAttribute("disabled"));
        }

        [TestMethod]
        public void Counter_EC01b_WhenInitialCountIsNegative_CountStartsAtZero()
        {
            // Arrange
            var counter = Render<Counter>(parameters => parameters.Add(p => p.InitialCount, -5));
            
            // Act & Assert
            var countText = counter.Find("p[role='status']").TextContent;
            Assert.AreEqual("Current count: 0", countText);
        }
    }
}