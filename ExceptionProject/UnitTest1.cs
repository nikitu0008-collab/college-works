using NUnit.Framework;

namespace ExceptionProject;

public class Tests
{
    public int Divide(int a, int b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Нельзя делить на ноль");
        }

        return a / b;
    }

    public void SayHello(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name), "Имя не может быть пустым");
        }

        Console.WriteLine($"Меня зовут {name}");
    }

    public void CheckAge(int age)
    {
        if (age < 0 || age > 150)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Возраст должен быть от 0 до 150");
        }

        Console.WriteLine($"Возраст {age}, подходит");
    }

    public int GetItem(int[] items, int index)
    {
        if (index < 0 || index >= items.Length)
        {
            throw new IndexOutOfRangeException("Индекс вне границ массива");
        }

        return items[index];
    }

    private bool _isReady;

    public void DoWork()
    {
        if (!_isReady)
        {
            throw new InvalidOperationException("Вызовите Prepare()");
        }

        Console.WriteLine("Работа выполнена");
    }

    public void Prepare()
    {
        _isReady = true;
    }
}

public class ExceptionProgramTest
{
    private Tests _program;

    [SetUp]
    public void SetUp()
    {
        _program = new Tests();
    }

    [Test]
    public void Divide_WhenDivisorIsZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<DivideByZeroException>(() => _program.Divide(10, 0));
    }

    [Test]
    public void SayHello_WhenNameIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _program.SayHello(null));
    }

    [Test]
    public void SayHello_WhenNameIsEmpty_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _program.SayHello(""));
    }

    [Test]
    public void CheckAge_WhenAgeIsNegative_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _program.CheckAge(-1));
    }

    [Test]
    public void CheckAge_WhenAgeIsTooHigh_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _program.CheckAge(200));
    }

    [Test]
    public void GetItem_WhenIndexOutOfRange_ThrowsIndexOutOfRangeException()
    {
        int[] numbers = { 1, 2, 3 };
        Assert.Throws<IndexOutOfRangeException>(() => _program.GetItem(numbers, 5));
    }

    [Test]
    public void DoWork_WhenNotPrepared_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => _program.DoWork());
    }
}
