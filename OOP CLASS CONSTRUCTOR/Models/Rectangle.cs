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
