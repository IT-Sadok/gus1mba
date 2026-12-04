namespace Task1;

public class Book
{
    private string _title;
    private string _author;
    private int _date;
    private double _price;
    private string _unique;
    private BookStatus _status = BookStatus.Available;

    public string Title { get { return _title; } }
    public string Author { get { return _author; } }
    public string Unique { get { return _unique; } }
    public BookStatus Status { get { return _status; }
      
    }
    

    public Book(string title, string author, int date, double price, string unique)
    {
        _title = title;
        _author = author;
        _date = date;
        _price = price;
        _unique = unique;
    }

    public bool canGetBook()
    {
        if (_status == BookStatus.Available)
        {
            _status = BookStatus.IsUse;
            return true;
        }
         return false;
    }
    
    public bool canReturnBook()
    {
        if (_status == BookStatus.IsUse)
        {
            _status = BookStatus.Available;
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return "Title: " + _title + ", Author: " + _author + ", Date: " + _date + ", Price: " + _price + ", Unique: " + _unique;
    }
    
    
    
    

    

}