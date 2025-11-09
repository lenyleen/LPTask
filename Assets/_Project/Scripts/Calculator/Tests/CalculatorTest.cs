using System.Linq;
using NUnit.Framework;

namespace Lenyk.Calculator.Tests
{
    [TestFixture]
    public class SumCalculatorExtendedTests
    {
        private SumCalculator _calculator;

        [SetUp]
        public void Setup()
        {
            _calculator = new SumCalculator();
        }

        #region Valid Cases

        [Test]
        public void Sum_SingleNumber_ReturnsFailure()
        {
            var result = _calculator.Calculate("123");
            Assert.IsFalse(result.IsSuccess);
        }

        [Test]
        public void Sum_TwoNumbers_ReturnsCorrectResult()
        {
            var result = _calculator.Calculate("10+20");
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(30, result.Result);
            Assert.AreEqual("10+20 = 30", result.FormattedResult);
        }

        [Test]
        public void Sum_MultipleNumbers_ReturnsCorrectResult()
        {
            var result = _calculator.Calculate("1+2+3+4+5");
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(15, result.Result);
            Assert.AreEqual("1+2+3+4+5 = 15", result.FormattedResult);
        }

        [Test]
        public void Sum_ZeroValues_ReturnsCorrectResult()
        {
            var result = _calculator.Calculate("0+0+0");
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(0, result.Result);
            Assert.AreEqual("0+0+0 = 0", result.FormattedResult);
        }

        [Test]
        public void Sum_MaxLongValuePlusZero_ReturnsCorrectResult()
        {
            var result = _calculator.Calculate($"{long.MaxValue}+0");
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(long.MaxValue, result.Result);
            Assert.AreEqual($"{long.MaxValue}+0 = {long.MaxValue}", result.FormattedResult);
        }

        #endregion

        #region Invalid Cases

        [Test]
        public void Sum_NullInput_ReturnsFailure()
        {
            var result = _calculator.Calculate(null);
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("NaN = Error", result.FormattedResult);
        }

        [Test]
        public void Sum_EmptyString_ReturnsFailure()
        {
            var result = _calculator.Calculate("");
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual("N/A = Error", result.FormattedResult);
        }

        [Test]
        public void Sum_LeadingPlusSign_ReturnsFailure()
        {
            var result = _calculator.Calculate("+1+2");
            Assert.IsFalse(result.IsSuccess);
        }

        [Test]
        public void Sum_TrailingPlusSign_ReturnsFailure()
        {
            var result = _calculator.Calculate("1+2+");
            Assert.IsFalse(result.IsSuccess);
        }

        [Test]
        public void Sum_DoublePlusSign_ReturnsFailure()
        {
            var result = _calculator.Calculate("1++2");
            Assert.IsFalse(result.IsSuccess);
        }

        [Test]
        public void Sum_InvalidCharacter_ReturnsFailure()
        {
            var result = _calculator.Calculate("1+a+2");
            Assert.IsFalse(result.IsSuccess);
        }

        [Test]
        public void Sum_SpaceInEquation_ReturnsFailure()
        {
            var result = _calculator.Calculate("1 + 2");
            Assert.IsFalse(result.IsSuccess);
        }

        [Test]
        public void Sum_NegativeNumber_ReturnsFailure()
        {
            var result = _calculator.Calculate("1+-2");
            Assert.IsFalse(result.IsSuccess);
        }

        #endregion

        #region Overflow Cases

        [Test]
        public void Sum_OverflowDuringParsing_ReturnsFailure()
        {
            var result = _calculator.Calculate("9223372036854775808");
            Assert.IsFalse(result.IsSuccess);
        }

        [Test]
        public void Sum_OverflowDuringAccumulation_ReturnsFailure()
        {
            var result = _calculator.Calculate($"{long.MaxValue}+{long.MaxValue}");
            Assert.IsFalse(result.IsSuccess);
        }

        [Test]
        public void Sum_CloseToOverflowButValid_ReturnsSuccess()
        {
            var result = _calculator.Calculate("9223372036854775806+1");
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(long.MaxValue, result.Result);
        }
        
        [Test]
        public void Sum_ManyNumbers_ReturnsCorrectResult()
        {
            var numbers = Enumerable.Repeat("1", 1000);
            var equation = string.Join("+", numbers);
            var expectedResult = 1000L;

            var result = _calculator.Calculate(equation);

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(expectedResult, result.Result);
            Assert.AreEqual($"{equation} = {expectedResult}", result.FormattedResult);
        }
        
        #endregion
    }
}