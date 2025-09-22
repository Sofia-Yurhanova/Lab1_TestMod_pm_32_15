using Microsoft.VisualStudio.TestTools.UnitTesting;
using CalcClassBr;
using System;

namespace lab1_test
{
    [TestClass]
    public class UnitTest1
    {
        /// <summary>
        /// тест, коли обидва числа додатні
        /// </summary>
        [TestMethod]
        public void Mod_PositiveNumbers()
        {
            long a = 50;
            long b = 10;
            int exp = 0;
            int actual = CalcClass.Mod(a, b);
            Assert.AreEqual(exp, actual);
        }
        /// <summary>
        /// тест, коли ділене від'ємне
        /// </summary>
        [TestMethod]
        public void Mod_NegativeDividend()
        {
            long a = -10;
            long b = 3;
            int exp = -1;
            int actual = CalcClass.Mod(a, b);
            Assert.AreEqual(exp, actual);
        }
        /// <summary>
        /// тест, коли дільник від'ємний
        /// </summary>
        [TestMethod]
        public void Mod_DivisorBiggerThanDividend()
        {
            long a = 5;
            long b = 10;
            int exp = 5;
            int actual = CalcClass.Mod(a, b);
            Assert.AreEqual(exp, actual);
        }
        /// <summary>
        /// тест, коли дільник від'ємний
        /// </summary>
        [TestMethod]
        public void Mod_NegitiveDivisor()
        {
            long a = 10;
            long b = -3;
            int exp = 1;
            int actual = CalcClass.Mod(a, b);
            Assert.AreEqual(exp, actual);
        }
        /// <summary>
        /// тест, коли дільник дорівнює 1
        /// </summary>
        [TestMethod]
        public void Mod_DivideByOne()
        {
            long a = 100;
            long b = 1;
            int exp = 0;
            int actual = CalcClass.Mod(a, b);
            Assert.AreEqual(exp, actual);
        }
        /// <summary>
        /// тест, коли дільник дорівнює 0
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Mod_DivideByZero()
        {
            long a = 10;
            long b = 0;
            CalcClass.Mod(a, b);
        }
        /// <summary>
        /// тест, коли ділене дорівнює int.MaxValue
        /// </summary>
        [TestMethod]
        public void Mod_MaxValue()
        {
            long a = int.MaxValue;
            long b = 3;
            int exp = int.MaxValue%3;
            int actual = CalcClass.Mod(a, b);
            Assert.AreEqual(exp, actual);
        }
        /// <summary>
        /// тест, коли ділене дорівнює int.MinValue
        /// </summary>
        [TestMethod]
        public void Mod_MinValue()
        {
            long a = int.MinValue;
            long b = 3;
            int exp = int.MinValue % 3;
            int actual = CalcClass.Mod(a, b);
            Assert.AreEqual(exp, actual);
        }
    }
}
