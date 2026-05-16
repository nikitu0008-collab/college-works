namespace SmartHome
{
    public class TimeOfDayHelper
    {
        public string GetTimeOfDay(int hour)
        {
            if (hour < 0 || hour > 23)
                return "Ошибка: неверный час";

            if (hour >= 0 && hour <= 5)
                return "Ночь: выключите свет";

            if (hour >= 6 && hour <= 11)
                return "Утро: включите мягкий свет";

            if (hour >= 12 && hour <= 17)
                return "День: включите яркий свет";

            // hour от 18 до 23
            return "Вечер: включите теплый свет";
        }
    }
}