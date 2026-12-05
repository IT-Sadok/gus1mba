namespace Task1;

public class ServiceLibrary
{
    public readonly ILibrary repository;
    public ServiceLibrary( ILibrary r)
    {
        repository = r;
    }
    
    public void AddBook(Book book ) 
        => repository.AddBook(book);

    public List<Book> GetAllBooks()
    {
        return repository.GetAllBooks();
    }

    public bool DeleteBook(string unique)
    => repository.DeleteBook(unique);
    
    public List<Book> FindBookAuthor(string author)
    => repository.FindBookAuthor(author);
    
    public List<Book> FindBookTitle(string title)
    => repository.FindBookTitle(title);

    public Book ProceessReturnBook(string unique)
        => repository.ProcessReturnBook(unique);
    
    public Book ProceessGetBook(string unique)
    => repository.ProcessGetBook(unique);
}
