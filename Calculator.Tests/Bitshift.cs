
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculator.Core.Programmer;

namespace Calculator.Tests.Programmer
{
    [TestClass]
    public class BitShiftingTests
    {
        private readonly BitShifting shifting = new BitShifting();

        // Logical shifts

        [TestMethod]
        public void LogicalLeftShift_ShouldShiftBitsToLeft()
        {
            Assert.AreEqual(48u, shifting.LogicalLeftShift(12u, 2));
        }

        [TestMethod]
        public void LogicalRightShift_ShouldShiftBitsToRight()
        {
            Assert.AreEqual(37u, shifting.LogicalRightShift(150u, 2));
        }

        // Arithmetic shifts

        [TestMethod]
        public void ArithmeticLeftShift_ShouldShiftBitsToLeft()
        {
            Assert.AreEqual(-20, shifting.ArithmeticLeftShift(-10, 1));
        }

        [TestMethod]
        public void ArithmeticRightShift_ShouldPreserveSignBit()
        {
            Assert.AreEqual(-5, shifting.ArithmeticRightShift(-10, 1));
        }

        [TestMethod]
        public void ArithmeticRightShift_ShouldWorkWithPositiveNumbers()
        {
            Assert.AreEqual(3, shifting.ArithmeticRightShift(12, 2));
        }

        // Circular shifts

        [TestMethod]
        public void RotateLeft_ShouldRotateBitsToLeft()
        {
            Assert.AreEqual(int.MinValue, shifting.RotateLeft(0x40000000, 1));
        }

        [TestMethod]
        public void RotateRight_ShouldRotateBitsToRight()
        {
            Assert.AreEqual(int.MinValue, shifting.RotateRight(1, 1));
        }

        [TestMethod]
        public void RotateLeft_ShouldWrapBitsAround()
        {
            Assert.AreEqual(3, shifting.RotateLeft(unchecked((int)0x80000001), 1));
        }
    }
}
