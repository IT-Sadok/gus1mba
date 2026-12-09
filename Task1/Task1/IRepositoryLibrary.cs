using System.Reflection.Metadata;

namespace Task1;

public interface IRepositoryLibrary
{
     public void Save(List<Book> books);
     public List<Book> Load();





}