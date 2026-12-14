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
