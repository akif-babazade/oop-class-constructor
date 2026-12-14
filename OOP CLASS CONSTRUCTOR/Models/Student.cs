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
