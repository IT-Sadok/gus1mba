namespace Task1;

public class ServiceLibrary
{
    public readonly ILibrary repository;
    public ServiceLibrary( ILibrary r)
    {
        repository = r;
    }

    public void AddBook(string title, string author, int year, decimal price, string id)
    {
        foreach (var addBook in repository.Books)
        {
            if (addBook.Id == id)
            {
                throw new Exception("Invalid book ID");
            }
        }
        repository.Books.Add(new Book(title, author, year, price, id));
        repository.Save();
    }
    
       

    public List<Book> PrintAllBooks()
    {
        return repository.Books;
    }

    public bool DeleteBook(string id)
    {
        var deleteBook = repository.Books.
            Where(b=>b.Id == id ).FirstOrDefault();
        if (deleteBook == null)
        {
            return false;
        }
        else 
        {
            repository.Books.Remove(deleteBook);
            repository.Save();
            return true;
        }
    }
    
    public List<Book> FindBookAuthor(string author)
    {
        return repository.Books.Where(b => b.Author == author).ToList();
    }

    public List<Book> FindBookTitle(string title)
    {
        return repository.Books.Where(b => b.Title == title).ToList();
    }

    public Book FindBookUniqueCode(string unique)
    {
        var book = repository.Books.Where(b => b.Id == unique).FirstOrDefault();
        return book;
    }
    
}
