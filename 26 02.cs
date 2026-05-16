using System;

public class Person
{
    public string FirstName { get; }
    public string LastName { get; }
    private int _age;

    public int Age
    {
        get => _age;
        set
        {
            if (value < 0 || value > 150)
                throw new ArgumentException("Age must be between 0 and 150.");
            _age = value;
        }
    }

    public Person(string firstName, string lastName, int age)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }
}

public class Car
{
    public string Brand { get; }
    public string Model { get; }
    private int _year;
    private int _mileageKm;

    public int Year
    {
        get => _year;
        set
        {
            if (value < 1886 || value > DateTime.Now.Year)
                throw new ArgumentException($"Year must be between 1886 and {DateTime.Now.Year}.");
            _year = value;
        }
    }

    public int MileageKm
    {
        get => _mileageKm;
        set
        {
            if (value < _mileageKm)
                throw new ArgumentException("New mileage cannot be less than current mileage.");
            _mileageKm = value;
        }
    }

    public Car(string brand, string model, int year, int mileageKm)
    {
        Brand = brand;
        Model = model;
        Year = year;
        MileageKm = mileageKm;
    }

    public void Drive(int km)
    {
        if (km < 0) throw new ArgumentException("Distance cannot be negative.");
        MileageKm += km;
    }
}

public class Student
{
    public string Name { get; }
    private string _group;
    private int _grade;

    public string Group
    {
        get => _group;
        set => _group = value;
    }

    public int Grade
    {
        get => _grade;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentException("Grade must be between 0 and 100.");
            _grade = value;
        }
    }

    public Student(string name, string group, int grade)
    {
        Name = name;
        Group = group;
        Grade = grade;
    }

    public bool IsPassed()
    {
        return Grade >= 60;
    }
}

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Pages { get; }
    private int _currentPage;

    public int CurrentPage
    {
        get => _currentPage;
        set
        {
            if (value < 1 || value > Pages)
                throw new ArgumentException($"Page number must be between 1 and {Pages}.");
            _currentPage = value;
        }
    }

    public Book(string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
        CurrentPage = 1;
    }

    public void NextPage()
    {
        if (_currentPage < Pages)
        {
            _currentPage++;
        }
    }
}

public class Smartphone
{
    public string Brand { get; }
    private int _batteryPercent;
    public bool IsLocked { get; private set; }

    public int BatteryPercent
    {
        get => _batteryPercent;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentException("Battery percent must be between 0 and 100.");
            _batteryPercent = value;
        }
    }

    public Smartphone(string brand, int batteryPercent)
    {
        Brand = brand;
        BatteryPercent = batteryPercent;
        IsLocked = false;
    }

    public void Lock()
    {
        IsLocked = true;
    }

    public void Unlock()
    {
        IsLocked = false;
    }

    public void Charge(int amount)
    {
        if (amount < 0) throw new ArgumentException("Charge amount cannot be negative.");
        int newCharge = _batteryPercent + amount;
        BatteryPercent = newCharge > 100 ? 100 : newCharge;
    }
}

public class BankCard
{
    public string OwnerName { get; }
    private double _balance;
    public bool IsBlocked { get; private set; }

    public double Balance => _balance;

    public BankCard(string ownerName, double balance)
    {
        OwnerName = ownerName;
        if (balance < 0) throw new ArgumentException("Initial balance cannot be negative.");
        _balance = balance;
        IsBlocked = false;
    }

    public void Block()
    {
        IsBlocked = true;
    }

    public void Unblock()
    {
        IsBlocked = false;
    }

    public void Deposit(double amount)
    {
        if (IsBlocked) throw new InvalidOperationException("Card is blocked.");
        if (amount <= 0) throw new ArgumentException("Deposit amount must be positive.");
        _balance += amount;
    }

    public void Pay(double amount)
    {
        if (IsBlocked) throw new InvalidOperationException("Card is blocked.");
        if (amount <= 0) throw new ArgumentException("Payment amount must be positive.");
        if (_balance - amount < 0) throw new InvalidOperationException("Insufficient funds.");
        _balance -= amount;
    }
}