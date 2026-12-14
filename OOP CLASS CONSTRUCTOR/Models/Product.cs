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