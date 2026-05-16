using System;

namespace MathLibrary
{
    public class MathOperations
    {
        private int _precision = 2; // поле для хранения точности (по умолчанию)

        // Метод 1: деление
        public double Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль невозможно");
            return (double)a / b;
        }

        // Метод 2: квадратный корень
        public double Sqrt(double x)
        {
            if (x < 0)
                throw new ArgumentException("Нельзя извлечь квадратный корень из отрицательного числа");
            return Math.Sqrt(x);
        }

        // Метод 3: преобразование строки в целое число
        public int ParseNumber(string input)
        {
            if (!int.TryParse(input, out int result))
                throw new FormatException("Некорректный формат числа");
            return result;
        }

        // Метод 4: вычисление процента от суммы
        public double CalculatePercent(double total, double percent)
        {
            if (percent < 0 || percent > 100)
                throw new ArgumentOutOfRangeException(nameof(percent), "Процент должен быть от 0 до 100");
            return total * percent / 100.0;
        }

        // Метод 5: установка точности округления
        public void SetPrecision(int precision)
        {
            if (precision < 0 || precision > 15)
                throw new ArgumentOutOfRangeException(nameof(precision), "Точность должна быть от 0 до 15");
            _precision = precision;
        }

        // Дополнительно: метод для получения текущей точности (для проверок)
        public int GetPrecision() => _precision;
    }
}