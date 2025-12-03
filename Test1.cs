using Lab2;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab2.Tests
{
    [TestClass]
    public class Variant3ATests
    {
        [TestMethod]
        public void Variant3A_CorrectData()
        {
            int[] data = { 0, -3, 2, 4, -7, 10 };

            int sumOdd, firstNeg, lastNeg;
            long product;

            // ЗМІНА: Викликаємо Program.Variant3A
            Program.Variant3A( // ТУТ ЗМІНА
                data,
                out sumOdd,
                out product,
                out firstNeg,
                out lastNeg);

            Assert.AreEqual(-3 + 4 + 10, sumOdd);
            Assert.AreEqual(1, firstNeg);
            Assert.AreEqual(4, lastNeg);
            Assert.AreEqual(2 * 4, product);    // 2 і 4 — між від’ємними
        }
    }
}