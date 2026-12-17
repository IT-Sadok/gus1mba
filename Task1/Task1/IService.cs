namespace Task1;

public interface IService
{
    public void AddBook(string title, string author, int year, decimal price, string id);
    public List<Book> GetBookList();
    public bool DeleteBookById(string id);
    public List<Book> GetBooksByAuthor(string author);
    public BookSearchStatus BorrowBook(string id);
    public List<Book> GetBooksByTitle(string title);
    public BookSearchStatus ReturnBook(string id);
    public string ChangeBookInformationByIdBook(string id, string title, string author, int year, decimal price);
}