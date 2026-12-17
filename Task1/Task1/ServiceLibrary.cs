namespace Task1;

public class ServiceLibrary: IService
{
    private readonly IRepositoryLibrary _repository;
    private readonly List<Book> _books;
    private readonly object _lock = new object();
    public ServiceLibrary( IRepositoryLibrary r)
    {
        _repository = r;
        _books = _repository.Load();
    }

    public void AddBook(string title, string author, int year, decimal price, string id)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                _books.Add(new Book(title, author, year, price, id));
                _repository.Save(_books);
            }
            else
            {
                throw new ArgumentException("Book already exists with the same Id!");

            }
        }

    }
    
    public List<Book> GetBookList()
    {
        return _books.ToList();
    }

    public bool DeleteBookById(string id)
    {
        lock (_lock)
        {
            var deleteBook = _books.FirstOrDefault(b => b.Id == id);
            if (deleteBook == null) return false;
            _books.Remove(deleteBook);
            _repository.Save(_books);
            return true;
        }
    }
    
    public List<Book> GetBooksByAuthor(string author) 
        =>_books.Where(b => b.Author == author).ToList();
    

    public List<Book> GetBooksByTitle(string title)
        => _books.Where(b => b.Title == title).ToList();
    

    private Book? GetBookById(string id)
    {
        var book = _books.FirstOrDefault(b => b.Id == id);
        return book;
    }

    public BookSearchStatus BorrowBook(string id)
    {
        lock (_lock)
        {
            var book = GetBookById(id);
            if (book == null)
            {
                return BookSearchStatus.NotFound;
            }

            if (!book.UseBook())
            {
                return BookSearchStatus.Error;
            }

            _repository.Save(_books);
            return BookSearchStatus.CorrectFound;
        }
    }

    public BookSearchStatus ReturnBook(string id)
    {
        lock (_lock)
        {
            var book = GetBookById(id);
            if (book == null)
            {
                return BookSearchStatus.NotFound;
            }

            if (!book.ReturnBook())
            {
                return BookSearchStatus.Error;
            }

            _repository.Save(_books);
            return BookSearchStatus.CorrectFound;
        }
    }
    
    public string ChangeBookInformationByIdBook(string id, string title, string author, int year, decimal price)
    {
        if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author) || string.IsNullOrEmpty(id) || year <= 0 ||
            price <= 0)
        {
            return "Error";
        }

        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            book.Title = title;
            book.Author = author;
            book.Date = year;
            book.Price = price;
            _repository.Save(_books);
            return "Correct";
        }
    }
    
    
    
}
