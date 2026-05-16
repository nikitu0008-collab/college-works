namespace ProjectException;

// public class Tests
// {
//     [SetUp]
//     public void Setup()
//     {
//     }

//     [Test]
//     public void Test1()
//     {
//         Assert.Pass();
//     }
// }


public class ExceptionProgram {
    public int Divide(int a, int b) {
        if (b == 0) {
            throw new DivideByZeroException("Нельзя делить на ноль!");
        }

        return a/b;
    }

    public void SayHello(string name) {
        if (string.IsNullOrEmpty(name)) {
            throw new ArgumentException("name", "Имя не может быть пустым!");
        }
    }

    public void checkAge(int age) {
        if (age < 0 || age > 150) {
            throw new ArgumentOutOfRangeException("age", "Возраст должен быть от 0 до 150!");
        }

        Console.WriteLine($"Воазраст {age} подходит");
    }

    public int GetItem(int[] items, int index) {
        if (index < 0 || index >= items.Length) {
            throw new IndexOutOfRangeException("Индекс вне границ массива");
        }
        return items[index];
    }

    private bool _isReady = false;

    public void DoWork() {
        if (!_isReady) {
            throw new InvalidOperationException("Сначала вызовите метод Prepare()");
        }
    }

    public void Prepare() {
        _isReady = true;
    }
}

public class ExceptionParamTest {
    public ExceptionProgram _program;
    [SetUp]
    public void Setup() {
        _program = new ExceptionProgram();
    }
    // Тест1
    [Test]
    public void Divide_WhenDivizorIsZero_ThrowsDivideByZeroException() {
        Assert.Throws<DivideByZeroException>(() => _program.Divide(10, 0));
    }
    [Test]
    public void SayHello_WhenNameIsNull_ThrowsArgumumentNullException() {
        Assert.Throws<ArgumentNullException>(() => _program.SayHello(null));
    }
    [Test]
    public void SayHello_WhenNameIsEmpty_ThrowsArgumentNullException() {
        Assert.Throws<ArgumentNullException>(() => _program.SayHello(""));
    }
    [Test]
    public void CheckAge_WhenAgeIsNegative_ThrowsArgumentOutOfRangeException() {
        Assert.Throws<ArgumentOutOfRangeException>(()=> _program.checkAge(-1));
    }
    [Test]
    public void CheckAge_WhenAgeIsTooHigh_ThrowsArgumentOutOfRangeException() {
        Assert.Throws<ArgumentOutOfRangeException>(()=> _program.checkAge(200));
    }
    [Test]
    public void GetItem_WhenIndexOutOfRange_ThrowsIndexOutOfRangeException() {
        int[] numbers = {1,2,3};
        Assert.Throws<IndexOutOfRangeException>(()=> _program.GetItem(numbers, 5));
    }
}