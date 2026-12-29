using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Calculator.Core.Standard;

namespace Calculator.test
{
    [TestClass]
    public class StandardCalculatorTests
    {
        [TestMethod]
        public void Add_TwoPositiveNumber_ReturnsTheirSum()
        {
            //Arrange
            StandardCalculator calculator = new StandardCalculator();

            //Act
            double result = calculator.Add(10, 20);

            //Assert
            Assert.AreEqual(30, result);
        }
    }
}
