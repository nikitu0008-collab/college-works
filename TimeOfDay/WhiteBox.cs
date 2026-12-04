using NUnit.Framework;

namespace SmartHome.Tests
{
    [TestFixture]
    public class TimeOfDayHelperTests
    {
        private TimeOfDayHelper _helper;

        [SetUp]
        public void Setup()
        {
            _helper = new TimeOfDayHelper();
        }
        [Test]
        public void GetTimeOfDay_NegativeHour_ReturnsError()
        {
            // Arrange
            int hour = -5;

            // Act
            string result = _helper.GetTimeOfDay(hour);

            // Assert
            Assert.That(result, Is.EqualTo("Ошибка: неверный час"));
        }

        [Test]
        public void GetTimeOfDay_HourGreaterThan23_ReturnsError()
        {
            // Arrange
            int hour = 25;

            // Act
            string result = _helper.GetTimeOfDay(hour);

            // Assert
            Assert.That(result, Is.EqualTo("Ошибка: неверный час"));
        }

        [Test]
        public void GetTimeOfDay_Hour0_ReturnsNight()
        {
            Assert.That(_helper.GetTimeOfDay(0), Is.EqualTo("Ночь: выключите свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour3_ReturnsNight()
        {
            Assert.That(_helper.GetTimeOfDay(3), Is.EqualTo("Ночь: выключите свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour5_ReturnsNight()
        {
            Assert.That(_helper.GetTimeOfDay(5), Is.EqualTo("Ночь: выключите свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour6_ReturnsMorning()
        {
            Assert.That(_helper.GetTimeOfDay(6), Is.EqualTo("Утро: включите мягкий свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour9_ReturnsMorning()
        {
            Assert.That(_helper.GetTimeOfDay(9), Is.EqualTo("Утро: включите мягкий свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour11_ReturnsMorning()
        {
            Assert.That(_helper.GetTimeOfDay(11), Is.EqualTo("Утро: включите мягкий свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour12_ReturnsDay()
        {
            Assert.That(_helper.GetTimeOfDay(12), Is.EqualTo("День: включите яркий свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour15_ReturnsDay()
        {
            Assert.That(_helper.GetTimeOfDay(15), Is.EqualTo("День: включите яркий свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour17_ReturnsDay()
        {
            Assert.That(_helper.GetTimeOfDay(17), Is.EqualTo("День: включите яркий свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour18_ReturnsEvening()
        {
            Assert.That(_helper.GetTimeOfDay(18), Is.EqualTo("Вечер: включите теплый свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour20_ReturnsEvening()
        {
            Assert.That(_helper.GetTimeOfDay(20), Is.EqualTo("Вечер: включите теплый свет"));
        }

        [Test]
        public void GetTimeOfDay_Hour23_ReturnsEvening()
        {
            Assert.That(_helper.GetTimeOfDay(23), Is.EqualTo("Вечер: включите теплый свет"));
        }

        [Test]
        public void GetTimeOfDay_BoundaryValues_ReturnsCorrectTime()
        {
            // arrange
            var boundaries = new (int hour, string expected)[]
            {
                (-1, "Ошибка: неверный час"),
                (0, "Ночь: выключите свет"),
                (5, "Ночь: выключите свет"),
                (6, "Утро: включите мягкий свет"),
                (11, "Утро: включите мягкий свет"),
                (12, "День: включите яркий свет"),
                (17, "День: включите яркий свет"),
                (18, "Вечер: включите теплый свет"),
                (23, "Вечер: включите теплый свет"),
                (24, "Ошибка: неверный час")
            };

            // act и assert
            foreach (var b in boundaries)
            {
                Assert.That(_helper.GetTimeOfDay(b.hour), Is.EqualTo(b.expected),
                    $"Ошибка для часа {b.hour}");
            }
        }
    }
}