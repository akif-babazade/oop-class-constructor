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
