using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

using NUnit.Framework;

namespace WBTesting06_03_26
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }

    class Helper
    {
        public string GetAirQuality(int aqi)
        {
            if (aqi < 0) return "Ошибка: индекс не может быть отрицательным";
            else if (aqi < 51) return "Хорошее качество";
            else if (aqi < 101) return "Удовлетворительное";
            else if (aqi < 151) return "Вредно для чувствительных групп";
            else if (aqi < 201) return "Вредно";
            else if (aqi < 301) return "Очень вредно";
            else return "Опасно для жизни";
        }
    }

    [TestFixture]
    class Testing
    {
        [Test]
        public void TestBorderAreas()
        {
            string result = "";
            var helper = new Helper();

            result = helper.GetAirQuality(-1);
            Assert.That(result, Is.EqualTo("Ошибка: индекс не может быть отрицательным"));

            result = helper.GetAirQuality(0);
            Assert.That(result, Is.EqualTo("Хорошее качество"));

            result = helper.GetAirQuality(50);
            Assert.That(result, Is.EqualTo("Хорошее качество"));

            result = helper.GetAirQuality(51);
            Assert.That(result, Is.EqualTo("Удовлетворительное"));

            result = helper.GetAirQuality(100);
            Assert.That(result, Is.EqualTo("Удовлетворительное"));

            result = helper.GetAirQuality(101);
            Assert.That(result, Is.EqualTo("Вредно для чувствительных групп"));

            result = helper.GetAirQuality(150);
            Assert.That(result, Is.EqualTo("Вредно для чувствительных групп"));

            result = helper.GetAirQuality(151);
            Assert.That(result, Is.EqualTo("Вредно"));

            result = helper.GetAirQuality(200);
            Assert.That(result, Is.EqualTo("Вредно"));

            result = helper.GetAirQuality(201);
            Assert.That(result, Is.EqualTo("Очень вредно"));

            result = helper.GetAirQuality(300);
            Assert.That(result, Is.EqualTo("Очень вредно"));

            result = helper.GetAirQuality(301);
            Assert.That(result, Is.EqualTo("Опасно для жизни"));
        }
    }
    
}
