
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculator.Core.Programmer;

namespace Calculator.Tests.Programmer
{
    [TestClass]
    public class BaseConversionTests
    {
        private readonly BaseConversion converter = new BaseConversion();

        // Decimal to other bases

        [TestMethod]
        public void ConvertDecimalToBase_ShouldConvertToBinary()
        {
            Assert.AreEqual("11001", converter.ConvertDecimalToBase(25, 2));
        }

        [TestMethod]
        public void ConvertDecimalToBase_ShouldConvertToOctal()
        {
            Assert.AreEqual("31", converter.ConvertDecimalToBase(25, 8));
        }

        [TestMethod]
        public void ConvertDecimalToBase_ShouldConvertToHexadecimal()
        {
            Assert.AreEqual("19", converter.ConvertDecimalToBase(25, 16));
        }

        // Other bases to Decimal

        [TestMethod]
        public void ConvertBaseToDecimal_ShouldConvertBinaryToDecimal()
        {
            Assert.AreEqual(25, converter.ConvertBaseToDecimal("11001", 2));
        }

        [TestMethod]
        public void ConvertBaseToDecimal_ShouldConvertOctalToDecimal()
        {
            Assert.AreEqual(25, converter.ConvertBaseToDecimal("31", 8));
        }

        [TestMethod]
        public void ConvertBaseToDecimal_ShouldConvertHexadecimalToDecimal()
        {
            Assert.AreEqual(25, converter.ConvertBaseToDecimal("19", 16));
        }

        // Base to Base

        [TestMethod]
        public void ConvertBaseToBase_ShouldConvertBinaryToHexadecimal()
        {
            Assert.AreEqual("19", converter.ConvertBaseToBase("11001", 2, 16));
        }

        [TestMethod]
        public void ConvertBaseToBase_ShouldConvertBinaryToOctal()
        {
            Assert.AreEqual("31", converter.ConvertBaseToBase("11001", 2, 8));
        }

        [TestMethod]
        public void ConvertBaseToBase_ShouldConvertHexadecimalToBinary()
        {
            Assert.AreEqual("11001", converter.ConvertBaseToBase("19", 16, 2));
        }

        [TestMethod]
        public void ConvertBaseToBase_ShouldConvertOctalToHexadecimal()
        {
            Assert.AreEqual("19", converter.ConvertBaseToBase("31", 8, 16));
        }

        // Invalid input

        [TestMethod]
        public void ConvertBaseToDecimal_ShouldThrowFormatExceptionForInvalidDigit()
        {
            Assert.ThrowsExactly<FormatException>(
                () => converter.ConvertBaseToDecimal("102", 2));
        }

        [TestMethod]
        public void ConvertBaseToDecimal_ShouldThrowArgumentExceptionForUnsupportedBase()
        {
            Assert.ThrowsExactly<ArgumentException>(
                () => converter.ConvertBaseToDecimal("25", 5));
        }
    }
}

