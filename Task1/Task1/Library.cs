namespace Task1;

public class Library
{
    private List<Book> _Books;
    public Library(List<Book> books)
    {
        _Books = books;
    }
    
    public List<Book> Books { get { return _Books; } }

    public void AddBook()
    {
        Console.WriteLine("Adding book");
        Console.Write("Enter book title: ");
        var title = Console.ReadLine();
        Console.Write("Enter book author: ");
        var author = Console.ReadLine();
        Console.Write("Enter book year: ");
        var year = Int32.Parse(Console.ReadLine());
        Console.Write("Enter book price: ");
        var price = Double.Parse(Console.ReadLine());
        Console.Write("Enter book unique: ");
        var unique = Console.ReadLine();
        
        _Books.Add(new Book(title, author, year, price, unique));
    }

    public void AllBooks()
    {
        foreach (var book in Books)
        {
            Console.WriteLine(book.ToString());
        }
    }

    public void DeleteBook(string unique)
    {
        var delete = Books.
                                    Where(b=> b.Unique == unique).FirstOrDefault();
        if (delete != null)
        {
            _Books.Remove(delete);
            Console.WriteLine("Book deleted");
        }
        else 
            Console.WriteLine("Book not found");
   }

    public void FindBookTitle(string title)
    {
        var titles = Books
            .Where(b => b.Title == title).ToList();
        
        if (titles.Count == 0)
        {
            Console.WriteLine("No books found");
        }
        else
        {
            Console.WriteLine("Books found");
            foreach (var book in titles)
            {
                Console.WriteLine(book.ToString()); 
            }
        }
    }

    public void FindBookAuthor(string author)
    {
        var titles = Books
            .Where(b => b.Author == author).ToList();

        if (titles.Count == 0)
        {
            Console.WriteLine("No books found");
        }
        else
        {
            Console.WriteLine("Books found");
            foreach (var book in titles)
            {
                Console.WriteLine(book.ToString());
            }
        }
    }

    public void ReturnBook(string unique)
        {
            var book = Books
                .Where(b => b.Unique == unique).FirstOrDefault();

            if (book == null)
            {
                Console.WriteLine("Book not found");
            }

            else if (book.canReturnBook() )
            {
                Console.WriteLine("You return a book");
            }
            
            else Console.WriteLine("Book is not used");
        }
    
    public void GetBook(string unique)
    {
        var book = Books
            .Where(b => b.Unique == unique).FirstOrDefault();

        if (book == null)
        {
            Console.WriteLine("Book not found");
        }

        else if (book.canGetBook())
        {
            Console.WriteLine("You get a book");
        }
            
        else Console.WriteLine("Book is unavaible");
    }
    
    //для тестів
    public void Add(Book book)
    {
        _Books.Add(book);
    }
}