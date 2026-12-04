

class Figure
{
    public virtual void Draw() { Console.WriteLine("Дефолт фигура"); }

    public virtual double GetArea() { return 0.0; }
}
class Circle : Figure
{
    public double Radius { get; set; }

    public Circle(double radius) { Radius = radius; }
    public override void Draw()
    {
        Console.WriteLine("Круг:");
        var print_circle = """"
               *****
             *       *
            *         *
             *       *
               *****
            """";
        Console.WriteLine(print_circle);
    }

    public override double GetArea() { return Math.PI * Radius * Radius; }
}

class Rectangle : Figure
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override void Draw()
    {
        Console.WriteLine("Прямоугольник:");
        var printRectangle = """
            #*************************************#           
            *                                     +           
            *                                     +           
            *                                     +           
            *                                     +           
            *                                     +           
            *                                     +           
            #+++++++++++++++++++++++++++++++++++++#
            """;
        Console.WriteLine(printRectangle);
    }

    public override double GetArea() { return Width * Height; }
}

class FigureManager
{
    public Figure CreateFigure(string type, params double[] parameters)
    {
        switch (type.ToLower())
        {
            case "circle":
                if (parameters.Length < 1)
                    throw new ArgumentException("Для круга нужен радиус.");
                return new Circle(parameters[0]);

            case "rectangle":
                if (parameters.Length < 2)
                    throw new ArgumentException("Для прямоугольника нужны ширина и высота.");
                return new Rectangle(parameters[0], parameters[1]);

            default:
                throw new ArgumentException($"Неизвестный тип фигуры: {type}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        FigureManager manager = new FigureManager();

        Figure circle = manager.CreateFigure("circle", 3.0);
        circle.Draw();
        Console.WriteLine($"Площадь: {circle.GetArea():F2}");
        Console.WriteLine();

        Figure rect = manager.CreateFigure("rectangle", 4.0, 2.5);
        rect.Draw();
        Console.WriteLine($"Площадь: {rect.GetArea():F2}");
    }
}

//    Возможность вызывать .Draw() у переменной типа Figure обеспечивается механизмом
//    полиморфизма: благодаря модификаторам virtual и override среда выполнения во время работы программы динамически определяет
//    реальный тип созданного объекта (Circle или Rectangle) и автоматически вызывает его конкретную реализацию метода. Фабрика FigureManager
//    создаёт нужные фигуры и возвращает их именно как базовый тип, что позволяет коду в Main единообразно работать с любыми
//    наследниками через одну общую ссылку. Такой подход делает архитектуру программы гибкой и легко расширяемой: добавление новых
//    фигур не потребует изменений в логике их вызова и использования.