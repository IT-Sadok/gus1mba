namespace Task1;

public class ServiceLibrary
{
    private readonly ILibrary repository;
    private readonly List<Book> books;
    public ServiceLibrary( ILibrary r)
    {
        repository = r;
        books = repository.Load();
    }

    public void AddBook(string title, string author, int year, decimal price, string id)
    {
        foreach (var addBook in books)
        {
            if (addBook.Id == id)
            {
                throw new Exception("Invalid book ID");
            }
        }
        books.Add(new Book(title, author, year, price, id));
        repository.Save(books);
    }
    
       

    public List<Book> GetBookList()
    {
        return books;
    }

    public bool DeleteBookById(string id)
    {
        var deleteBook = books.
            Where(b=>b.Id == id ).FirstOrDefault();
        if (deleteBook == null)
        {
            return false;
        }
        else 
        {
            books.Remove(deleteBook);
            repository.Save(books);
            return true;
        }
    }
    
    public List<Book> GetBooksByAuthor(string author)
    {
        return books.Where(b => b.Author == author).ToList();
    }

    public List<Book> GetBooksByTitile(string title)
    {
        return books.Where(b => b.Title == title).ToList();
    }

    public Book GetBookById(string unique)
    {
        var book = books.Where(b => b.Id == unique).FirstOrDefault();
        return book;
    }
    
}
