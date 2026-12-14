var students = new[]
{
    new Student { FirstName = "Ali", LastName = "Mammadov", Age = 20, GroupName = "A1" },
    new Student { FirstName = "Aysel", LastName = "Aliyeva", Age = 19, GroupName = "B2" },
    new Student { FirstName = "Murad", LastName = "Hasanov", Age = 21, GroupName = "C3" }
};

foreach (Student student in students)
{
    student.PrintInfo();
}

var car = new Car("Toyota", "Camry", "Black", 2024, 0);
car.Start();
car.ShowInfo();
car.Stop();

var rectangle = new Rectangle(5, 3);
Console.WriteLine($"Rectangle area: {rectangle.CalculateArea()}");
Console.WriteLine($"Rectangle perimeter: {rectangle.CalculatePerimeter()}");

var defaultBook = new Book();
var titledBook = new Book("Clean Code");
var completeBook = new Book("The Pragmatic Programmer", "Andrew Hunt", 352, 39.99m);
defaultBook.ShowInfo();
titledBook.ShowInfo();
completeBook.ShowInfo();

var employees = new[]
{
    new Employee(1, "Leyla Karimova", 2500m, "IT"),
    new Employee(2, "Rashad Aliyev", 2200m, "Finance"),
    new Employee(3, "Nigar Hasanli", 2000m, "HR")
};

foreach (Employee employee in employees)
{
    employee.IncreaseSalary(200m);
    employee.ShowInfo();
}

var circle = new Circle(4);
circle.ShowInfo();

var firstAccount = new BankAccount("AZ1001", "Ali Mammadov", 500m);
var secondAccount = new BankAccount("AZ1002", "Aysel Aliyeva", 1000m);
firstAccount.Deposit(150m);
secondAccount.Withdraw(250m);
firstAccount.ShowBalance();
secondAccount.ShowBalance();

var product = new Product(1, "Keyboard", 75m, 10);
product.Sell(2);
product.Restock(5);
product.ShowInfo();

new Student().PrintInfo();
new Car().ShowInfo();
var defaultRectangle = new Rectangle();
Console.WriteLine($"Default rectangle area: {defaultRectangle.CalculateArea()}");
new Employee().ShowInfo();
new Circle().ShowInfo();
new BankAccount().ShowBalance();
new Product().ShowInfo();

public class Student
{
    public string FirstName { get; set; } = "Elvin";
    public string LastName { get; set; } = "Guliyev";
    public int Age { get; set; } = 18;
    public string GroupName { get; set; } = "D4";

    public void PrintInfo()
    {
        Console.WriteLine($"Student: {FirstName} {LastName}, age: {Age}, group: {GroupName}");
    }
}

public class Car
{
    public string Brand { get; }
    public string Model { get; }
    public string Color { get; }
    public int Year { get; }
    public int Speed { get; }

    public Car(string brand = "Honda", string model = "Civic", string color = "White", int year = 2022, int speed = 0)
    {
        Brand = brand;
        Model = model;
        Color = color;
        Year = year;
        Speed = speed;
    }

    public void Start() => Console.WriteLine($"{Brand} {Model} started.");
    public void Stop() => Console.WriteLine($"{Brand} {Model} stopped.");

    public void ShowInfo()
    {
        Console.WriteLine($"Car: {Brand} {Model}, color: {Color}, year: {Year}, speed: {Speed}");
    }
}

public class Rectangle
{
    public double Width { get; }
    public double Height { get; }

    public Rectangle(double width = 10, double height = 4)
    {
        Width = width;
        Height = height;
    }

    public double CalculateArea() => Width * Height;
    public double CalculatePerimeter() => 2 * (Width + Height);
}

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int PageCount { get; set; }
    public decimal Price { get; set; }

    public Book()
    {
        Title = "Untitled";
        Author = "Anonymous";
        PageCount = 100;
        Price = 9.99m;
    }

    public Book(string title) : this()
    {
        Title = title;
    }

    public Book(string title, string author, int pageCount, decimal price)
    {
        Title = title;
        Author = author;
        PageCount = pageCount;
        Price = price;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Book: {Title}, author: {Author}, pages: {PageCount}, price: {Price:C}");
    }
}

public class Employee
{
    public int Id { get; }
    public string FullName { get; }
    public decimal Salary { get; private set; }
    public string Department { get; }

    public Employee(int id = 4, string fullName = "Kamran Safarov", decimal salary = 1800m, string department = "Marketing")
    {
        Id = id;
        FullName = fullName;
        Salary = salary;
        Department = department;
    }

    public void IncreaseSalary(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");
        }

        Salary += amount;
    }

    public decimal CalculateAnnualSalary() => Salary * 12;

    public void ShowInfo()
    {
        Console.WriteLine($"Employee: {Id}, {FullName}, salary: {Salary:C}, annual: {CalculateAnnualSalary():C}, department: {Department}");
    }
}

public class Circle
{
    private const double Pi = 3.14;

    public double Radius { get; }

    public Circle(double radius = 5)
    {
        Radius = radius;
    }

    public double CalculateArea() => Pi * Radius * Radius;
    public double CalculateCircumference() => 2 * Pi * Radius;

    public void ShowInfo()
    {
        Console.WriteLine($"Circle: radius: {Radius}, area: {CalculateArea()}, circumference: {CalculateCircumference()}");
    }
}

public class BankAccount
{
    public string AccountNumber { get; }
    public string OwnerName { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string accountNumber = "AZ1003", string ownerName = "Murad Hasanov", decimal balance = 300m)
    {
        if (balance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(balance), "Initial balance cannot be negative.");
        }

        AccountNumber = accountNumber;
        OwnerName = ownerName;
        Balance = balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");
        }

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");
        }

        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient balance.");
        }

        Balance -= amount;
    }

    public void ShowBalance()
    {
        Console.WriteLine($"{OwnerName} ({AccountNumber}) balance: {Balance:C}");
    }
}

public class Product
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; private set; }

    public Product(int id = 4, string name = "Mouse", decimal price = 25m, int stock = 20)
    {
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be greater than zero.");
        }

        if (stock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stock), "Stock cannot be negative.");
        }

        Id = id;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public void Sell(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        if (quantity > Stock)
        {
            throw new InvalidOperationException("Not enough stock.");
        }

        Stock -= quantity;
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        Stock = checked(Stock + quantity);
    }

    public decimal CalculateTotalValue() => Price * Stock;

    public void ShowInfo()
    {
        Console.WriteLine($"Product: {Id}, {Name}, price: {Price:C}, stock: {Stock}, total value: {CalculateTotalValue():C}");
    }
}