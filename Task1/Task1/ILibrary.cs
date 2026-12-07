using System.Reflection.Metadata;

namespace Task1;

public interface ILibrary
{
     public void AddBook(Book book);
     public List<Book> GetAllBooks();
     public void DeleteBook(Book book);
    
     
     
     


}