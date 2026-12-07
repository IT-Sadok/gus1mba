namespace Task1;

public class InputReader
{
    public readonly ServiceLibrary serviceLibrary;

    public InputReader(ServiceLibrary service)
    {
        serviceLibrary = service;
    }

        public void AddBook()
        {
            Console.WriteLine("Adding book");
            Console.Write("Enter book title: ");
            var title = Console.ReadLine();
            if (string.IsNullOrEmpty(title))
            {
                throw new ArgumentException("Book title cannot be empty");
            }
            Console.Write("Enter book author: ");
            var author = Console.ReadLine();
            if (string.IsNullOrEmpty(author))
            {
                throw new ArgumentException("Book author cannot be empty");
            }
            Console.Write("Enter book year: ");
            if (!int.TryParse(Console.ReadLine(), out int year))
            {
                throw new Exception(("Invalid year"));
            }
            Console.Write("Enter book price: ");
            if (!Decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                 throw new Exception("Invalid price");
            }
            Console.Write("Enter book unique: ");
            var unique = Console.ReadLine();
            if (string.IsNullOrEmpty(unique))
            {
                throw new ArgumentException("Book author cannot be empty");
            }
            Book book = new Book(title, author, year, price, unique);
            serviceLibrary.AddBook(book);
            Console.WriteLine("Book added");
        }
    
    public void GetAllBooks()
    {
        foreach (var book in serviceLibrary.PrintAllBooks())
        {
            Console.WriteLine(book.ToString());
        }
    }

    public void DeleteBook()
    {
        Console.WriteLine("Enter book unique: ");
        var unique = Console.ReadLine();
        if (string.IsNullOrEmpty(unique))
        {
            throw new ArgumentException("Book unique cannot be empty");
        }
        else if (serviceLibrary.DeleteBook(unique))
        {
            Console.WriteLine("Book deleted");
        }
        else
        {
            Console.WriteLine("Book not found");
        }
    }

    public void GetAllBookAuthors()
    {
        Console.WriteLine("Enter book author: ");
        var unique = Console.ReadLine();
        if (string.IsNullOrEmpty(unique))
        {
            throw new ArgumentException("Book author cannot be empty");
        }
         if (serviceLibrary.FindBookAuthor(unique).Count >= 1)
        {
            Console.WriteLine("Book authors found");
            foreach (var book in serviceLibrary.FindBookAuthor(unique))
            {
                Console.WriteLine(book.ToString());
            }
        }
        else Console.WriteLine("Book authors not found");
    }

    public void GetAllBookTitles()
    {
        Console.WriteLine("Enter book title: ");
        var author = Console.ReadLine();
        if (string.IsNullOrEmpty(author))
        {
            throw new ArgumentException("Book title cannot be empty");
        }
        else if (serviceLibrary.FindBookTitle(author).Count >= 1)
        {
            Console.WriteLine("Book title found");
            foreach (var book in serviceLibrary.FindBookTitle(author))
            {
                Console.WriteLine(book.ToString());
            }
        }
        else Console.WriteLine("Book title not found");
    }

    public void ProceessReturnBook()
    {
        Console.WriteLine("Enter book unique: ");
        var unique = Console.ReadLine();
        if (string.IsNullOrEmpty(unique))
        {
            throw new ArgumentException("Book unique cannot be empty");
        }

        if (serviceLibrary.FindBookUniqueCode(unique).CanReturnBook())
        {
            Console.WriteLine("Book returned");
        }
        else 
        {
            Console.WriteLine("You have problem because book is not returned");
        }
       
    }

    public void ProceessGetBook()
    {
        Console.WriteLine("Enter book unique: ");
        var unique = Console.ReadLine();
        if (string.IsNullOrEmpty(unique))
        {
            throw new ArgumentException("Book unique cannot be empty");
        }

        if (serviceLibrary.FindBookUniqueCode(unique).CanGetBook())
        {
            Console.WriteLine("You get book");
        }
        else Console.WriteLine("You have problem");
    }
}