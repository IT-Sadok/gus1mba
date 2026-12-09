using System.Text.Json.Serialization;

namespace Task1;

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Date { get; }
    public decimal Price { get; }
    public string Id { get; }
    [JsonInclude]
    public BookStatus Status { get; private set; } = BookStatus.Available;
      
    
    public Book(string title, string author, int date, decimal price, string id)
    {
        Title = title;
        Author = author;
        Date = date;
        Price = price;
        Id = id;
    }

    public bool UseBook()
    {
        if (Status == BookStatus.InUse)
        {
            return false;
        }
        Status = BookStatus.InUse;
        return true ;
        
    }
    
    public bool ReturnBook()
    {
        if (Status == BookStatus.Available)
        {
            return false;
        }
        Status = BookStatus.Available;
        return true;
    }

    public override string ToString()
    {
        return "Title: " + Title + ", Author: " + Author + ", Date: " + Date + ", Price: " + Price + ", Unique: " + Id + ", Status:"+Status;
    }
}