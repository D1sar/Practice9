using Microsoft.VisualStudio.TestTools.UnitTesting;
using FunctionVariant2;
using System;

namespace FunctionVariant2Tests
{
    [TestClass]
    public class FunctionCalculatorTests
    {
        FunctionCalculator calculator = new FunctionCalculator();

        [TestMethod]
        public void Calculate_FirstCase_ReturnsCorrectValue()
        {
            // x + 5 < 0 и c = 0: 1 / (a * x) - b
            double actual = calculator.Calculate(2, 1, 0, -7);
            double expected = 1.0 / (2 * -7) - 1;
            Assert.AreEqual(expected, actual, 0.0001, "Первый случай вычислен неверно");
        }

        [TestMethod]
        public void Calculate_SecondCase_ReturnsCorrectValue()
        {
            // x + 5 > 0 и c != 0: (x - a) / (x - 1)
            double actual = calculator.Calculate(2, 0, 3, 5);
            Assert.AreEqual(0.75, actual, 0.0001, "Второй случай вычислен неверно");
        }

        [TestMethod]
        public void Calculate_OtherCaseWhenXPlusFiveIsZero_ReturnsCorrectValue()
        {
            // x + 5 = 0: 10 * x / (c - 2)
            double actual = calculator.Calculate(1, 1, 4, -5);
            Assert.AreEqual(-25, actual, 0.0001, "Остальные случаи вычислены неверно");
        }

        [TestMethod]
        public void Calculate_OtherCaseWhenCIsZeroAndXIsPositive_ReturnsCorrectValue()
        {
            // x + 5 > 0 и c = 0: 10 * x / (c - 2)
            double actual = calculator.Calculate(1, 1, 0, 1);
            Assert.AreEqual(-5, actual, 0.0001, "Остальные случаи вычислены неверно");
        }

        [TestMethod]
        public void Calculate_DifferentCases_ReturnDifferentValues()
        {
            double firstCaseResult = calculator.Calculate(2, 1, 0, -7);
            double secondCaseResult = calculator.Calculate(2, 1, 3, 5);
            Assert.AreNotEqual(firstCaseResult, secondCaseResult);
        }

        [TestMethod]
        public void Calculate_ValidValues_ResultIsNumber()
        {
            double actual = calculator.Calculate(2, 1, 3, 5);
            Assert.IsFalse(double.IsNaN(actual));
            Assert.IsFalse(double.IsInfinity(actual));
        }

        [TestMethod]
        public void Calculate_FirstCaseWhenAIsZero_ThrowsDivideByZeroException()
        {
            Assert.ThrowsExactly<DivideByZeroException>(() => calculator.Calculate(0, 1, 0, -7));
        }

        [TestMethod]
        public void Calculate_SecondCaseWhenXIsOne_ThrowsDivideByZeroException()
        {
            Assert.ThrowsExactly<DivideByZeroException>(() => calculator.Calculate(2, 1, 3, 1));
        }

        [TestMethod]
        public void Calculate_OtherCaseWhenCIsTwo_ThrowsDivideByZeroException()
        {
            Assert.ThrowsExactly<DivideByZeroException>(() => calculator.Calculate(1, 1, 2, -5));
        }
    }
}
