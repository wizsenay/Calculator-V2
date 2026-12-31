
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculator.Core.Programmer;

namespace Calculator.Tests.Programmer
{
    [TestClass]
    public class BitwiseTests
    {
        private readonly Bitwise bitwise = new Bitwise();

        [TestMethod]
        public void And_ShouldReturnCorrectResult()
        {
            Assert.AreEqual(8, bitwise.AND(12, 10));
        }

        [TestMethod]
        public void Or_ShouldReturnCorrectResult()
        {
            Assert.AreEqual(14, bitwise.OR(12, 10));
        }

        [TestMethod]
        public void Xor_ShouldReturnCorrectResult()
        {
            Assert.AreEqual(6, bitwise.XOR(12, 10));
        }

        [TestMethod]
        public void Not_ShouldReturnCorrectResult()
        {
            Assert.AreEqual(-13, bitwise.NOT(12));
        }
    }
}
