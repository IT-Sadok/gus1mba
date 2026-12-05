using System.Xml.Linq;

namespace Task1;
using System.Text.Json;
using System.Text.Json.Serialization;
public class JSONRepository: ILibrary
{
    private readonly string _path;
    
    public List<Book> Books { get; }
    
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JSONRepository(string path)
    {
        _path = path;
        Books = Load();
    }
    
    public void AddBook(Book b)
    {
        Books.Add(b);
        Save();
    }

    public List<Book> GetAllBooks()
    {
        return Books;
    }

     public bool DeleteBook(string unique)
     {
        var deleteBook = Books.
            Where(b=>b.Unique == unique ).FirstOrDefault();
        if (deleteBook == null)
            return false;
        
        Books.Remove(deleteBook);
        Save();
        return true;
     }

     public List<Book> FindBookAuthor(string author)
     {
         return Books.Where(b => b.Author == author).ToList();
     }

     public List<Book> FindBookTitle(string title)
     {
         return Books.Where(b => b.Title == title).ToList();
     }

     public Book ProcessReturnBook(string unique)
     {
         var book = Books.Where(b => b.Unique == unique).FirstOrDefault();
         return book;
     }

     public Book ProcessGetBook(string unique)
     {
         var book = Books.Where(b => b.Unique == unique).FirstOrDefault();
         return book;
     }
     
     public void Save()
     {
         File.WriteAllText(_path, JsonSerializer.Serialize(Books, Options));
     }

     private List<Book> Load()
     {
         if (!File.Exists(_path))
             return new List<Book>();

         try
         {
             var json = File.ReadAllText(_path);
             return JsonSerializer.Deserialize<List<Book>>(json, Options) ?? new List<Book>();
         }
         catch (JsonException)
         {
             return new List<Book>(); 
         }
     }

}