using NUnit.Framework;
using System;

namespace DiscountCalculatorLib.Tests
{
    [TestFixture]
    public class DiscountCalculatorTests
    {
        private DiscountCalculator _calculator;

        [SetUp]
        public void Setup()
        {
            _calculator = new DiscountCalculator();
        }

        // Тест №1: сумма 1500 -> скидка 10% -> итог 1350
        [Test]
        public void CalculateFinalPrice_Amount1500_Returns1350()
        {
            // Arrange
            decimal amount = 1500m;
            decimal expected = 1350m;

            // Act
            decimal actual = _calculator.CalculateFinalPrice(amount);

            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест №2: сумма 500 -> скидка 0% -> итог 500
        [Test]
        public void CalculateFinalPrice_Amount500_Returns500()
        {
            decimal amount = 500m;
            decimal expected = 500m;

            decimal actual = _calculator.CalculateFinalPrice(amount);

            Assert.AreEqual(expected, actual);
        }

        // Тест №3: граничное значение 1000 -> скидка 0% (скидка только при >1000) -> итог 1000
        [Test]
        public void CalculateFinalPrice_Amount1000_Returns1000()
        {
            decimal amount = 1000m;
            decimal expected = 1000m;

            decimal actual = _calculator.CalculateFinalPrice(amount);

            Assert.AreEqual(expected, actual);
        }

        // Тест №4: сумма 1001 -> скидка 10% -> итог 900.9
        [Test]
        public void CalculateFinalPrice_Amount1001_Returns900Point9()
        {
            decimal amount = 1001m;
            decimal expected = 900.9m;

            decimal actual = _calculator.CalculateFinalPrice(amount);

            Assert.AreEqual(expected, actual);
        }

        // Тест №5: отрицательная сумма (-100) -> должно быть выброшено исключение
        [Test]
        public void CalculateFinalPrice_NegativeAmount_ThrowsArgumentException()
        {
            decimal amount = -100m;

            // Проверяем, что метод выбрасывает ожидаемое исключение
            Assert.Throws<ArgumentException>(() => _calculator.CalculateFinalPrice(amount));
        }
    }
}