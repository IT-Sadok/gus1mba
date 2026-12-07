namespace Task1;

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Date { get; }
    public decimal Price { get; }
    public string IDBook { get; }
    public BookStatus Status { get; set; } = BookStatus.Available;
      
    
    

    public Book(string title, string author, int date, decimal price, string idBook)
    {
        Title = title;
        Author = author;
        Date = date;
        Price = price;
        IDBook = idBook;
    }

    public bool CanGetBook()
    {
        if (Status == BookStatus.Available)
        {
            Status = BookStatus.InUse;
            return true;
        }
         return false;
    }
    
    public bool CanReturnBook()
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
        return "Title: " + Title + ", Author: " + Author + ", Date: " + Date + ", Price: " + Price + ", Unique: " + IDBook + ", Status:"+Status;
    }
}