using System.Reflection.Metadata;

namespace Task1;

public interface ILibrary
{
     public List<Book> Books { get; set; }
     public void Save();
     public List<Book> Load();





}