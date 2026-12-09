namespace Task1;

public class ConsoleCommandHandler
{
    private readonly IService serviceLibrary;

    public ConsoleCommandHandler(IService service)
    {
        serviceLibrary = service;
    }

    public void AddBook(string title, string author, int year, decimal price, string id)
        {
            serviceLibrary.AddBook(title, author, year, price, id);
        }
    
    public IReadOnlyList<Book> GetAllBooks()
    {
        return serviceLibrary.GetBookList();
    }

    public bool DeleteBook(string id)
    {
        return serviceLibrary.DeleteBookById(id);
    }

    public List<Book> GetBooksByAuthor(string author)
    {
        return serviceLibrary.GetBooksByAuthor(author);
    }

    public List<Book> GetBooksByTitle(string title)
    {
        return serviceLibrary.GetBooksByTitle(title);
    }

   

    public BookSearchStatus BorrowBook(string id)
    {
        return serviceLibrary.BorrowBook(id);
    }

    public BookSearchStatus ReturnBook(string id)
    {
        return serviceLibrary.ReturnBook(id);
    }
    
    public string ReadString()
    {
        var line = Console.ReadLine(); 
        if (string.IsNullOrEmpty(line))
        {
            throw new ArgumentException("Text cannot be empty");
        }

        return line;
    }

    public int ReadInt()
    {
        if (!int.TryParse(Console.ReadLine(), out int input))
        {
            throw new Exception("Invalid year");
        }
        return input;
    }

    public decimal ReadDecimal()
    {
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            throw new Exception("Invalid price");
        }
        return price;
    }
}

