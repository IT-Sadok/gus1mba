namespace Task1;

public class ServiceLibrary
{
    public readonly ILibrary repository;
    public ServiceLibrary( ILibrary r)
    {
        repository = r;
    }

    public void AddBook(Book book)
    {
        foreach (var addBook in repository.GetAllBooks())
        {
            if (addBook.IDBook == book.IDBook);
            {
                throw new Exception("Invalid book ID");
            }
        }
        repository.AddBook(book);
    }
    
       

    public List<Book> PrintAllBooks()
    {
        return repository.GetAllBooks();
    }

    public bool DeleteBook(string unique)
    {
        var deleteBook = repository.GetAllBooks().
            Where(b=>b.IDBook == unique ).FirstOrDefault();
        if (deleteBook == null)
            return false;
        else
        {
            repository.DeleteBook(deleteBook);
            return true;
        }
    }
    
    public List<Book> FindBookAuthor(string author)
    {
        return repository.GetAllBooks().Where(b => b.Author == author).ToList();
    }

    public List<Book> FindBookTitle(string title)
    {
        return repository.GetAllBooks().Where(b => b.Title == title).ToList();
    }

    public Book FindBookUniqueCode(string unique)
    {
        var book = repository.GetAllBooks().Where(b => b.IDBook == unique).FirstOrDefault();
        return book;
    }
    
}
