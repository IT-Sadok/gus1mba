namespace Task1;

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Date { get; }
    public decimal Price { get; }
    public string Id { get; }
    public BookStatus Status { get;set; } = BookStatus.Available;
      
    
    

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
        if (Status == BookStatus.Available)
        {
            Status = BookStatus.InUse;
            return true ;
        }
        else
        {
            return false;
        }
    }
    
    public bool ReturnBook()
    {
        if (Status == BookStatus.InUse)
        {
            Status = BookStatus.Available;
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return "Title: " + Title + ", Author: " + Author + ", Date: " + Date + ", Price: " + Price + ", Unique: " + Id + ", Status:"+Status;
    }
}