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
