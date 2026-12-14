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
