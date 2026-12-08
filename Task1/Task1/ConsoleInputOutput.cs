namespace Task1;

public class ConsoleInputOutput
{
    private readonly ServiceLibrary serviceLibrary;

    public ConsoleInputOutput(ServiceLibrary service)
    {
        serviceLibrary = service;
    }

    public void PrintAddBook()
        {
            Console.WriteLine("Adding book");
            serviceLibrary.AddBook(ReturnTitle(), ReturnAuthor(), ReturnYear(), ReturnPrice(), ReturnIdBook());
            Console.WriteLine("Book added");
        }
    
    public void PrintAllBooks()
    {
        foreach (var book in serviceLibrary.GetBookList())
        {
            Console.WriteLine(book.ToString());
        }
    }

    public void PrintDeleteBook()
    {
        var id = ReturnIdBook();
        if (serviceLibrary.DeleteBookById(id))
        {
            Console.WriteLine("Book deleted");
        }
        else
        {
            Console.WriteLine("Book not found");
        }
    }

    public void PrintBooksByAuthor()
    {
        var author  = ReturnAuthor();
         if (serviceLibrary.GetBooksByAuthor(author).Count >= 1)
        {
            Console.WriteLine("Book authors found");
            foreach (var book in serviceLibrary.GetBooksByAuthor(author))
            {
                Console.WriteLine(book.ToString());
            }
        }
        else Console.WriteLine("Book authors not found");
    }

    public void PrintBooksByTitle()
    {
        var title =ReturnTitle();
        
        if (serviceLibrary.GetBooksByTitile(title).Count >= 1)
        {
            Console.WriteLine("Book title found");
            foreach (var book in serviceLibrary.GetBooksByTitile(title))
            {
                Console.WriteLine(book.ToString());
            }
        }
        else Console.WriteLine("Book title not found");
    }

    public void PrintProceessReturnBook()
    {
        if (serviceLibrary.GetBookById(ReturnIdBook()).ReturnBook())
        {
            Console.WriteLine("Book returned");
        }
        else 
        {
            Console.WriteLine("You have problem because book is not returned");
        }
       
    }

    public void PrintProceessGetBook()
    {
        if (serviceLibrary.GetBookById(ReturnIdBook()).UseBook())
        {
            Console.WriteLine("You get book");
        }
        else Console.WriteLine("You have problem");
    }

    
    
    private string ReturnIdBook()
    {
        Console.WriteLine("Enter Id book  : ");
        var Id = Console.ReadLine();
        if (string.IsNullOrEmpty(Id))
        {
            throw new ArgumentException("Id Book cannot be empty");
        }
        return Id;
    }

    private string ReturnAuthor()
    {
        Console.Write("Enter book author: ");
        var author = Console.ReadLine();
        if (string.IsNullOrEmpty(author))
        {
            throw new ArgumentException("Book author cannot be empty");
        }
        return author;
    }

    private string ReturnTitle()
    {
        Console.Write("Enter book title: ");
        var title = Console.ReadLine();
        if (string.IsNullOrEmpty(title))
        {
            throw new ArgumentException("Book title cannot be empty");
        }
        return title;
    }
    
    private int ReturnYear()
    {
        Console.Write("Enter book year: ");
        if (!int.TryParse(Console.ReadLine(), out int year))
        {
            throw new Exception(("Invalid year"));
        }
        return year;
    }
    
    private decimal ReturnPrice()
    {
        Console.Write("Enter book price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            throw new Exception("Invalid price");
        }
        return price;
    }
}

