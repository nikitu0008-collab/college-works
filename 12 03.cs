using System;

// задача 1
public struct Point2D
{
    private int x;
    private int y;

    public Point2D(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public int X
    {
        get => x;
        set => x = value;
    }

    public int Y
    {
        get => y;
        set => y = value;
    }

    public override string ToString()
    {
        return $"Point2D({x}, {y})";
    }
}

// задача 2
public class Book
{
    private string title;
    private string author;

    public Book(string title, string author)
    {
        this.title = title;
        this.author = author;
    }

    public string Title
    {
        get => title;
        set => title = value;
    }

    public string Author
    {
        get => author;
        set => author = value;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Книга: \"{Title}\" — {Author}");
    }
}

// задача 3
public class CounterClass
{
    private int count = 0;

    public void Increment()
    {
        count++;
    }

    public int Count => count;

    public override string ToString()
    {
        return $"CounterClass: count = {count}";
    }
}

public struct CounterStruct
{
    private int count;

    public CounterStruct(int count = 0)
    {
        this.count = count;
    }

    public void Increment()
    {
        count++;
    }

    public int Count => count;

    public override string ToString()
    {
        return $"CounterStruct: count = {count}";
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("ЗАДАЧА 1: Структура Point2D (значимый тип) ===");
        Point2D a = new Point2D(10, 20);
        Point2D b = a;
        Console.WriteLine($"До изменения: a = {a}, b = {b}");

        a.X = 99;
        a.Y = 88;
        Console.WriteLine($"После изменения a: a = {a}, b = {b}");
        Console.WriteLine("Вывод: координаты b не изменились, т.к. структура копирует значения.\n");

        Console.WriteLine("=== ЗАДАЧА 2: Класс Book (ссылочный тип) ===");
        Book book1 = new Book("Война и мир", "Толстой");
        Book book2 = book1;
        Console.WriteLine("До изменения:");
        book1.DisplayInfo();
        book2.DisplayInfo();

        book1.Title = "Преступление и наказание";
        Console.WriteLine("\nПосле изменения book1.Title:");
        book1.DisplayInfo();
        book2.DisplayInfo();
        Console.WriteLine("Вывод: оба объекта изменились, т.к. переменные ссылаются на один объект в памяти.\n");

        Console.WriteLine("=== ЗАДАЧА 3: Счётчик — класс против структуры ===");

        Console.WriteLine("--- Счётчик-класс (ссылочный тип) ---");
        CounterClass c1 = new CounterClass();
        CounterClass c2 = c1;
        Console.WriteLine($"Начало: {c1}, {c2}");
        c1.Increment();
        c1.Increment();
        Console.WriteLine($"После c1.Increment() x2: {c1}, {c2}");
        Console.WriteLine($"c2.Count = {c2.Count} (изменился, т.к. это ссылка на тот же объект)\n");

        Console.WriteLine("--- Счётчик-структура (значимый тип) ---");
        CounterStruct s1 = new CounterStruct();
        CounterStruct s2 = s1;
        Console.WriteLine($"Начало: {s1}, {s2}");
        s1.Increment();
        Console.WriteLine($"После s1.Increment(): {s1}, {s2}");
        Console.WriteLine($"s2.Count = {s2.Count} (не изменился, т.к. структура скопировала значение)\n");

        Console.WriteLine("=== ИТОГ ===");
        Console.WriteLine("• Структуры (struct) — значимые типы: присваивание создаёт копию данных.");
        Console.WriteLine("• Классы (class) — ссылочные типы: присваивание копирует ссылку на объект.");
        Console.WriteLine("• Изменение поля структуры не влияет на копию; изменение поля класса влияет на все ссылки.");
    }
}