
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculator.Core.Scientific;

namespace Calculator.Tests
{
    [TestClass]
    public class ScientificCalculatorTests
    {
        private ScientificCalculator calculator = new ScientificCalculator();

        // SIN
        [TestMethod]
        public void Sin_Zero_ReturnsZero()
        {
            Assert.AreEqual(0.0, calculator.Sin(0), 1e-10);
        }

        [TestMethod]
        public void Sin_ThirtyDegrees_ReturnsHalf()
        {
            double result = calculator.Sin(Math.PI / 6);
            Assert.AreEqual(0.5, result, 1e-10);
        }

        // COS
        [TestMethod]
        public void Cos_Zero_ReturnsOne()
        {
            Assert.AreEqual(1.0, calculator.Cos(0), 1e-10);
        }

        [TestMethod]
        public void Cos_SixtyDegrees_ReturnsHalf()
        {
            double result = calculator.Cos(Math.PI / 3);
            Assert.AreEqual(0.5, result, 1e-10);
        }

        // TAN
        [TestMethod]
        public void Tan_FortyFiveDegrees_ReturnsOne()
        {
            double result = calculator.Tan(Math.PI / 4);
            Assert.AreEqual(1.0, result, 1e-10);
        }

        // COT
        [TestMethod]
        public void Cot_FortyFiveDegrees_ReturnsOne()
        {
            double result = calculator.Cot(Math.PI / 4);
            Assert.AreEqual(1.0, result, 1e-10);
        }

        [TestMethod]
        public void Cot_Zero_ThrowsException()
        {
            Assert.ThrowsExactly<DivideByZeroException>(
                () => calculator.Cot(0));
        }

        [TestMethod]
        public void Cot_Pi_ThrowsException()
        {
            Assert.ThrowsExactly<DivideByZeroException>(
                () => calculator.Cot(Math.PI));
        }

        // ASIN
        [TestMethod]
        public void Asin_Half_ReturnsThirtyDegrees()
        {
            double result = calculator.Asin(0.5);
            Assert.AreEqual(Math.PI / 6, result, 1e-10);
        }

        [TestMethod]
        public void Asin_InvalidInput_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.Asin(2));
        }

        // ACOS
        [TestMethod]
        public void Acos_Half_ReturnsSixtyDegrees()
        {
            double result = calculator.Acos(0.5);
            Assert.AreEqual(Math.PI / 3, result, 1e-10);
        }

        [TestMethod]
        public void Acos_InvalidInput_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.Acos(-2));
        }

        // ATAN
        [TestMethod]
        public void Atan_One_ReturnsFortyFiveDegrees()
        {
            double result = calculator.Atan(1);
            Assert.AreEqual(Math.PI / 4, result, 1e-10);
        }

        // ACOT
        [TestMethod]
        public void Acot_One_ReturnsFortyFiveDegrees()
        {
            double result = calculator.Acot(1);
            Assert.AreEqual(Math.PI / 4, result, 1e-10);
        }

        // PI AND E
        [TestMethod]
        public void PI_ReturnsMathematicalPi()
        {
            Assert.AreEqual(Math.PI, calculator.PI(), 1e-10);
        }

        [TestMethod]
        public void E_ReturnsEulerNumber()
        {
            Assert.AreEqual(Math.E, calculator.E(), 1e-10);
        }

        // EXPONENT
        [TestMethod]
        public void Exponent_ValidNumbers_ReturnsPower()
        {
            Assert.AreEqual(8.0, calculator.Exponent(2.0, 3.0), 1e-10);
        }

        [TestMethod]
        public void Exponent_NegativeExponent_ReturnsDecimal()
        {
            Assert.AreEqual(0.25, calculator.Exponent(2.0, -2.0), 1e-10);
        }

        // CUBE
        [TestMethod]
        public void Cube_PositiveNumber_ReturnsCube()
        {
            Assert.AreEqual(27.0, calculator.Cube(3), 1e-10);
        }

        [TestMethod]
        public void Cube_NegativeNumber_ReturnsNegativeCube()
        {
            Assert.AreEqual(-8.0, calculator.Cube(-2), 1e-10);
        }

        // GENERAL ROOT
        [TestMethod]
        public void Root_SquareRoot_ReturnsCorrectResult()
        {
            Assert.AreEqual(4.0, calculator.Root(16, 2), 1e-10);
        }

        [TestMethod]
        public void Root_CubeRoot_ReturnsCorrectResult()
        {
            Assert.AreEqual(3.0, calculator.Root(27, 3), 1e-10);
        }

        [TestMethod]
        public void Root_NegativeNumberWithOddDegree_ReturnsNegativeRoot()
        {
            Assert.AreEqual(-2.0, calculator.Root(-8, 3), 1e-10);
        }

        [TestMethod]
        public void Root_ZeroDegree_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.Root(16, 0));
        }

        [TestMethod]
        public void Root_NegativeNumberWithEvenDegree_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.Root(-16, 2));
        }

       

        // SQUARE ROOT
        [TestMethod]
        public void SquareRoot_PerfectSquare_ReturnsRoot()
        {
            Assert.AreEqual(5.0, calculator.SquareRoot(25), 1e-10);
        }

        [TestMethod]
        public void SquareRoot_NegativeNumber_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.SquareRoot(-25));
        }

        // CUBE ROOT
        [TestMethod]
        public void CubeRoot_PositiveNumber_ReturnsRoot()
        {
            Assert.AreEqual(3.0, calculator.CubeRoot(27), 1e-10);
        }

        [TestMethod]
        public void CubeRoot_NegativeNumber_ReturnsNegativeRoot()
        {
            Assert.AreEqual(-2.0, calculator.CubeRoot(-8), 1e-10);
        }

        // NATURAL LOGARITHM
        [TestMethod]
        public void Ln_EulerNumber_ReturnsOne()
        {
            Assert.AreEqual(1.0, calculator.Ln(Math.E), 1e-10);
        }

        [TestMethod]
        public void Ln_Zero_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.Ln(0));
        }

        [TestMethod]
        public void Ln_NegativeNumber_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.Ln(-5));
        }

        // LOG BASE 10
        [TestMethod]
        public void Log10_OneHundred_ReturnsTwo()
        {
            Assert.AreEqual(2.0, calculator.Log10(100), 1e-10);
        }

        [TestMethod]
        public void Log10_Zero_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.Log10(0));
        }

        [TestMethod]
        public void Log10_NegativeNumber_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.Log10(-10));
        }


        [TestMethod]
        public void Factorial_Zero_ReturnsOne()
        {
            Assert.AreEqual(1, calculator.Factorial(0));
        }

        [TestMethod]
        public void Factorial_One_ReturnsOne()
        {
            Assert.AreEqual(1, calculator.Factorial(1));
        }

        [TestMethod]
        public void Factorial_PositiveNumber_ReturnsCorrectResult()
        {
            Assert.AreEqual(120, calculator.Factorial(5));
        }

        [TestMethod]
        public void Factorial_LargeValidNumber_ReturnsCorrectResult()
        {
            Assert.AreEqual(3628800, calculator.Factorial(10));
        }

        [TestMethod]
        public void Factorial_NegativeNumber_ThrowsException()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => calculator.Factorial(-5));
        }       

        [TestMethod]
        public void Factorial_ExceedsDoubleRange_ThrowsException()
        {
            Assert.ThrowsExactly<OverflowException>(
                () => calculator.Factorial(171));
        }

    }
}
