using NUnit.Framework;
using System;

namespace MathLibrary.Tests
{
    [TestFixture]
    public class MathOperationsTests
    {
        private MathOperations _math;

        [SetUp]
        public void Setup()
        {
            _math = new MathOperations();
        }

        #region Divide tests

        [Test]
        public void Divide_WhenDivisorIsZero_ThrowsDivideByZeroException()
        {
            // Проверяем, что исключение выбрасывается
            Assert.Throws<DivideByZeroException>(() => _math.Divide(10, 0));
        }

        [Test]
        public void Divide_WhenDivisorIsNotZero_DoesNotThrowAnyException()
        {
            // Проверяем, что исключение НЕ выбрасывается
            Assert.DoesNotThrow(() => _math.Divide(10, 2));
        }

        #endregion

        #region Sqrt tests

        [Test]
        public void Sqrt_WhenXIsNegative_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _math.Sqrt(-4));
        }

        [Test]
        public void Sqrt_WhenXIsNonNegative_DoesNotThrowAnyException()
        {
            Assert.DoesNotThrow(() => _math.Sqrt(0));
            Assert.DoesNotThrow(() => _math.Sqrt(16));
            Assert.DoesNotThrow(() => _math.Sqrt(2.5));
        }

        #endregion

        #region ParseNumber tests

        [Test]
        public void ParseNumber_WhenInputIsNotAValidInteger_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => _math.ParseNumber("abc"));
            Assert.Throws<FormatException>(() => _math.ParseNumber("12.5"));
            Assert.Throws<FormatException>(() => _math.ParseNumber(""));
        }

        [Test]
        public void ParseNumber_WhenInputIsValidInteger_DoesNotThrowAnyException()
        {
            Assert.DoesNotThrow(() => _math.ParseNumber("123"));
            Assert.DoesNotThrow(() => _math.ParseNumber("-456"));
            Assert.DoesNotThrow(() => _math.ParseNumber("0"));
        }

        #endregion

        #region CalculatePercent tests

        [Test]
        public void CalculatePercent_WhenPercentOutOfRange_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _math.CalculatePercent(100, -5));
            Assert.Throws<ArgumentOutOfRangeException>(() => _math.CalculatePercent(100, 105));
        }

        [Test]
        public void CalculatePercent_WhenPercentInRange_DoesNotThrowAnyException()
        {
            Assert.DoesNotThrow(() => _math.CalculatePercent(200, 0));
            Assert.DoesNotThrow(() => _math.CalculatePercent(200, 50));
            Assert.DoesNotThrow(() => _math.CalculatePercent(200, 100));
        }

        #endregion

        #region SetPrecision tests

        [Test]
        public void SetPrecision_WhenPrecisionOutOfRange_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _math.SetPrecision(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => _math.SetPrecision(16));
        }

        [Test]
        public void SetPrecision_WhenPrecisionInRange_DoesNotThrowAnyException()
        {
            Assert.DoesNotThrow(() => _math.SetPrecision(0));
            Assert.DoesNotThrow(() => _math.SetPrecision(7));
            Assert.DoesNotThrow(() => _math.SetPrecision(15));
        }

        #endregion
    }
}