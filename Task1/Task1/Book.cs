namespace Task1;

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Date { get; }
    public double Price { get; }
    public string Unique { get; }
    public BookStatus Status { get; set; } = BookStatus.Available;
      
    
    

    public Book(string title, string author, int date, double price, string unique)
    {
        Title = title;
        Author = author;
        Date = date;
        Price = price;
        Unique = unique;
    }

    public bool CanGetBook()
    {
        if (Status == BookStatus.Available)
        {
            Status = BookStatus.IsUse;
            return true;
        }
         return false;
    }
    
    public bool CanReturnBook()
    {
        if (Status == BookStatus.IsUse)
        {
            Status = BookStatus.Available;
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return "Title: " + Title + ", Author: " + Author + ", Date: " + Date + ", Price: " + Price + ", Unique: " + Unique + ", Status:"+Status;
    }
}