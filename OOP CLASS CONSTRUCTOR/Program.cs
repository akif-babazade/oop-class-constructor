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
