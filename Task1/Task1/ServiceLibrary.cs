using System.Xml.Linq;

namespace Task1;

public class ServiceLibrary: IService
{
    private readonly IRepositoryLibrary repository;
    private readonly List<Book> books;
    public ServiceLibrary( IRepositoryLibrary r)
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
        if (books.Count >= 1)
        return books.ToList();
        else
        {
            throw new Exception("No books found");
        }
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

    public List<Book> GetBooksByTitle(string title)
    {
        return books.Where(b => b.Title == title).ToList();
    }

    public Book GetBookById(string id)
    {
        var book = books.Where(b => b.Id == id).FirstOrDefault();
        return book;
    }

    public BookSearchStatus BorrowBook(string id)
    {
        var book = GetBookById(id);
        if (book == null)
        {
            return BookSearchStatus.NotFound;
        }
        else if (book.UseBook())
        {
            repository.Save(books);
            return BookSearchStatus.CorrectFound;
        }
        else return BookSearchStatus.Error;
    }

    public BookSearchStatus ReturnBook(string id)
    {
        
        var book = GetBookById(id);
        if (book == null)
        {
            return BookSearchStatus.NotFound;
        }
        else if (book.ReturnBook())
        {
            repository.Save(books);
            return BookSearchStatus.CorrectFound;
        }
        else return BookSearchStatus.Error;
    }
    
    
    
}
