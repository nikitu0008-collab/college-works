using System;

namespace SmartHome
{
    public class SmartDevice
    {
        public string Name { get; init; }
        public double Power { get; init; }
        public bool IsOn { get; set; }

        public SmartDevice(string name, double power)
        {
            if (power <= 0) throw new ArgumentException("Мощность должна быть больше 0.");
            Name = name;
            Power = power;
            IsOn = false;
        }

        public virtual void TurnOn()
        {
            IsOn = true;
        }

        public virtual void TurnOff()
        {
            IsOn = false;
        }

        public virtual string GetStatus()
        {
            return $"{Name}: {(IsOn ? "Вкл" : "Выкл")}, {Power}Вт";
        }

        public override string ToString()
        {
            return $"{Name} [{(IsOn ? "Вкл" : "Выкл")}]";
        }

        public void ExecuteCommand(string command)
        {
            if (!IsOn) throw new InvalidOperationException("Устройство выключено.");
            Console.WriteLine($"{Name}: выполнена команда '{command}'");
        }
    }

    public class SmartLight : SmartDevice
    {
        public int Brightness { get; set; }

        public SmartLight(string name, double power, int brightness) : base(name, power)
        {
            if (brightness < 0 || brightness > 100) throw new ArgumentException("Яркость должна быть от 0 до 100.");
            Brightness = brightness;
            Console.WriteLine($"Создан светильник: {Name} [{Brightness}%], {Power}Вт");
        }

        public override void TurnOn()
        {
            base.TurnOn();
            Brightness = 100;
            Console.WriteLine($"Устройство {Name} включено");
        }

        public override void TurnOff()
        {
            base.TurnOff();
            Brightness = 0;
            Console.WriteLine($"{Name} выключен");
        }

        public override string GetStatus()
        {
            return $"{Name}: {(IsOn ? "Вкл" : "Выкл")}, {Power}Вт, {Brightness}%";
        }

        public override string ToString()
        {
            return $"Свет: {Name} [{Brightness}%]";
        }
    }

    class Program
    {
        static void Main()
        {
            SmartLight light = new SmartLight("Гостиная", 60, 75);
            Console.WriteLine(light.ToString());
            light.TurnOn();
            light.ExecuteCommand("Изменение цвета");
            Console.WriteLine(light.GetStatus());
            light.TurnOff();
        }
    }
}