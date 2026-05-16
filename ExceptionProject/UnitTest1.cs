using Microsoft.Testing.Platform.Extensions.Messages;
using NUnit.Framework.Internal;

namespace ExceptionProject;
//Данная программа будет на экзамене
public class Tests
{
    public int Divide(int a, int b)
    {
        if(b==0){
            throw new DivideByZeroException("Нельзя делить на ноль");
        }
        return a/b;
    }

    public void SayHello(string name)
    {
        if(string.IsNullOrEmpty(name)){
            throw new ArgumentNullException("name", "Имя не может быть пустым");
        }
        System.Console.WriteLine($"Меня зовут {name}");
    }
    public void CheckAge(int age)
    {
        if(age < 0 || age > 150)
        {
            throw new ArgumentException("age", "Возвраст должен от 0 до 150");
        }
        System.Console.WriteLine($"Возвраст {age}, подходит");
    }
    public int GetItem(int[] items, int index)
    {
        if(index < 0 || index >= items.Length)
        {
            throw new IndexOutOfRangeException("Индекс вне границе массива");
        }
        return items[index];
    }
    private bool _isReady = false;
    public void DoWork()
    {
        if (!_isReady)
        {
            throw new InvalidOperationException("Вызовите Prepare()");
        }
        System.Console.WriteLine("Работа выполнена");
    }
    public void Prepare()
    {
        _isReady = true;
    }
}
//Описание самих тестов, как их тестировать
public class ExceptionProgramTest
{
    private Tests _program;

    [SetUp]
    public void SetUp()
    {
        _program = new Tests();
    }
    [Test]
    //Чтобы тестировать исключение Assert.Throws
    public void Divide_WhenDivisorIsZero_ThrowsDivideByZeroException()
    {
        Assert.Throws<ArgumentNullException>(()=>_program.Divide(10,0));
    }
    [Test]
    public void SayHello_WhenNameIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(()=>_program.SayHello(""));
    }
    [Test]
    public void SayHello_WhenNameIsEmpty_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(()=>_program.SayHello(""));
    }
    [Test]
    public void CheckAge_WhenAgeIsTooHigh_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(()=>_program.CheckAge(200));
    }
    [Test]
    public void GetItem_WhenIndexOutOfRange_ThrowsIndexOutException()
    {
        int[] numbers = {1,2,3};
        Assert.Throws<IndexOutOfRangeException>(()=>_program.GetItem(numbers,5));
    }
    [Test]
    public void DoWork_WhenNotPrepared_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(()=>_program.DoWork());
    }
}