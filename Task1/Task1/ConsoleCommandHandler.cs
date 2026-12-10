namespace Task1;

public class ConsoleCommandHandler
{
    private readonly IService _serviceLibrary;

    public ConsoleCommandHandler(IService service)
    {
        _serviceLibrary = service;
    }

    public void AddBook()
    {
        var title = ReadString("\nEnter Book Title:");
        var author = ReadString("Enter Author:");
        var year = ReadInt("Enter Year:");
        var price = ReadDecimal("Enter Price:");
        var id = ReadString("Enter Id:");
        _serviceLibrary.AddBook(title, author, year, price, id);
    }
    
    public IReadOnlyList<Book> GetAllBooks()
    {
        return _serviceLibrary.GetBookList();
    }

    public bool DeleteBook()
    {
        var id = ReadString("Enter Id:");   
        return _serviceLibrary.DeleteBookById(id);
    }

    public List<Book> GetBooksByAuthor()
    {
        var author = ReadString("Enter Author:");
        return _serviceLibrary.GetBooksByAuthor(author);
    }

    public List<Book> GetBooksByTitle()
    {
        var title = ReadString("Enter Book Title:");
        return _serviceLibrary.GetBooksByTitle(title);
    }

   

    public BookSearchStatus BorrowBook()
    {
        var id = ReadString("Enter Book Id:");
        return _serviceLibrary.BorrowBook(id);
    }

    public BookSearchStatus ReturnBook()
    {
        var id = ReadString("Enter Book Id:");
        return _serviceLibrary.ReturnBook(id);
    }
    
    private string ReadString(string message)
    {
        Console.WriteLine(message);
        var line = Console.ReadLine(); 
        if (string.IsNullOrEmpty(line))
        {
            throw new ArgumentException("Text cannot be empty");
        }
        return line;
    }

    private int ReadInt(string message)
    {
        Console.WriteLine(message);
        if (!int.TryParse(Console.ReadLine(), out int input))
        {
            throw new Exception("Invalid year");
        }
        return input;
    }

    private decimal ReadDecimal(string message)
    {
        Console.WriteLine(message);
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            throw new Exception("Invalid price");
        }
        return price;
    }
}

