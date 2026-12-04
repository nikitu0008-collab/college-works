class Car
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public string Color { get; set; }

    public Car(string brand, string model, int year, string color)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Color = color;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Бренд - {Brand}, Модель - {Model}, {Year} года, цвет - {Color}");
    }
}

class Program
{
    static void Main()
    {
        Car car1 = new Car("car1", "model_car1", 2026, "Не чёрный");
        Car car2 = new Car("car2", "model_car2", 2027, "Не белый");
        Car car3 = new Car("car3", "model_car3", 2029, "чёрный");

        car1.DisplayInfo();
        car2.DisplayInfo();
        car3.DisplayInfo();
    }
}
