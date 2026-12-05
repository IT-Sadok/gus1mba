using System.Reflection.Metadata;

namespace Task1;

public interface ILibrary
{
     public void AddBook(Book book);
     public List<Book> GetAllBooks();

     public bool DeleteBook(string unique);
     
     public List<Book> FindBookAuthor(string author);
     public List<Book> FindBookTitle(string title);
     public Book ProcessReturnBook(string unique);
     public Book ProcessGetBook(string unique);
     
     


}