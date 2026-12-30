using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculator.Core.Standard;

namespace Calculator.Tests;

[TestClass]
public class StandardCalculatorTests
{
    [TestMethod]
    public void Add_TwoPositiveNumbers_ReturnsTheirSum()
    {
        // Arrange
        StandardCalculator calculator = new StandardCalculator();

        // Act
        double result = calculator.Add(10, 20);

        // Assert
        Assert.AreEqual(30, result);

        Assert.AreEqual(-7,calculator.Add(-5, -2));

        Assert.AreEqual(0, calculator.Add(0, 0));

        Assert.AreEqual(2, calculator.Add(-5, 7));        
    }


    [TestMethod]
    public void Sub_PositiveNumbers_ReturnsDifference()
    {
        // Arrange
        StandardCalculator calculator = new StandardCalculator();

        // Act
        double result = calculator.Sub(20, 5);

        // Assert
        Assert.AreEqual(15, result);
    }

    [TestMethod]
    public void Sub_NegativeNumbers_ReturnsCorrectDifference()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Sub(-10, -5);

        Assert.AreEqual(-5, result);
    }

    [TestMethod]
    public void Mul_PositiveNumbers_ReturnsProduct()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Mul(5, 4);

        Assert.AreEqual(20, result);
    }

    [TestMethod]
    public void Mul_NegativeNumbers_ReturnsPositiveProduct()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Mul(-5, -4);

        Assert.AreEqual(20, result);
    }

    [TestMethod]
    public void Div_ValidNumbers_ReturnsQuotient()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Div(20, 5);

        Assert.AreEqual(4, result);
    }

    [TestMethod]
    public void Div_DecimalResult_ReturnsCorrectQuotient()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Div(10, 4);

        Assert.AreEqual(2.5, result, 0.000001);
    }

    [TestMethod]
    public void Mod_ValidNumbers_ReturnsRemainder()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Mod(10, 3);

        Assert.AreEqual(1, result);
    }

    [TestMethod]
    public void Mod_NegativeDividend_ReturnsCorrectRemainder()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Mod(-10, 3);

        Assert.AreEqual(-1, result);
    }

    [TestMethod]
    public void Div_DivisorIsZero_ThrowsException()
    {
        StandardCalculator calculator = new StandardCalculator();

        Assert.ThrowsExactly<DivideByZeroException>(
            () => calculator.Div(10, 0));
    }

    [TestMethod]
    public void Mod_DivisorIsZero_ThrowsException()
    {
        StandardCalculator calculator = new StandardCalculator();

        Assert.ThrowsExactly<DivideByZeroException>(
            () => calculator.Mod(10, 0));
    }


    [TestMethod]
    public void Reciprocal_ValidNumber_ReturnsReciprocal()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Reciprocal(4);

        Assert.AreEqual(0.25, result, 0.000001);
    }

    [TestMethod]
    public void Reciprocal_Zero_ThrowsException()
    {
        StandardCalculator calculator = new StandardCalculator();

        Assert.ThrowsExactly<DivideByZeroException>(
            () => calculator.Reciprocal(0));
    }

    [TestMethod]
    public void Square_PositiveNumber_ReturnsSquare()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Square(5);

        Assert.AreEqual(25.0, result, 0.000001);
    }

    [TestMethod]
    public void SquareRoot_PerfectSquare_ReturnsSquareRoot()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.SquareRoot(25);

        Assert.AreEqual(5.0, result, 0.000001);
    }

    [TestMethod]
    public void SquareRoot_NegativeNumber_ThrowsException()
    {
        StandardCalculator calculator = new StandardCalculator();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => calculator.SquareRoot(-25));
    }

    [TestMethod]
    public void Percentage_ValidNumber_ReturnsDecimalPercentage()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.Percentage(50);

        Assert.AreEqual(0.5, result, 0.000001);
    }

    [TestMethod]
    public void Change_posetive_to_negativeNumber()
    {
        StandardCalculator calculator = new StandardCalculator();
        
        double result = calculator.ChangeSign(50);

        Assert.AreEqual(-50, result);
    }

    [TestMethod]
    public void Change_begative_to_posetiveNumber()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.ChangeSign(-50);

        Assert.AreEqual(50, result);
    }

    [TestMethod]
    public void Change_zero_to_zero()
    {
        StandardCalculator calculator = new StandardCalculator();

        double result = calculator.ChangeSign(0);

        Assert.AreEqual(0, result);
    }

}
