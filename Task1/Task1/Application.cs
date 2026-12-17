namespace Task1;

public class Application
{
   private readonly IService _serviceLibrary;

   private bool _applicationRunning = true;

   public Application(IService service)
   {
      _serviceLibrary = service;
   }
   public void StartApplication()
   {
      while (_applicationRunning)
      {
         PrintTitleText();
         if (!int.TryParse(Console.ReadLine(), out int startApp))
         {
            Console.WriteLine("Please enter a valid number");
         }
         else
         {

            switch (startApp)
            {
               case 1:
                  PrintAddBook();
                  break;
               case 2:
                  PrintDeleteBook();
                  break;
               case 3:
                  PrintAllBooks();
                  break;
               case 4:
                  PrintBorrowBook();
                  break;
               case 5:
                  PrintProceessReturnBook();
                  break;
               case 6:
                  PrintBooksByAuthor();
                  break;
               case 7:
                  PrintBooksByTitle();
                  break;
               case 0:
                  _applicationRunning = false;
                  break;
               default:
                  Console.WriteLine("Please enter a valid number");
                  break;
            }
         }
      }
   }
   
   void PrintTitleText()
   {
      Console.Write("1 - Add Book \n2 - Remove Book \n3 - View Books  \n4 - Get Book \n5 - Return Book \n6 - Find Book Author \n7 - Find Book Title \n0 - End app \n\nEnter your choice: ");
   }
   
   void PrintAddBook()
   {
      var title = ReadString("\nEnter Book Title:");
      var author = ReadString("Enter Author:");
      var year = ReadInt("Enter Year:");
      var price = ReadDecimal("Enter Price:");
      var id = ReadString("Enter Id:");
      _serviceLibrary.AddBook(title, author, year, price, id);
   }

   void PrintDeleteBook()
   {
      var id = ReadString("Enter Id:");   
      if (_serviceLibrary.DeleteBookById(id))
      {
         Console.WriteLine("\nBook deleted");
      }
   }

   void PrintAllBooks()
   {
      foreach (var book in _serviceLibrary.GetBookList())
      {
         Console.WriteLine(book.ToString());
      }
   }

   void PrintBorrowBook()
   {
      var id = ReadString("Enter Book Id:");
      var borrowBook = _serviceLibrary.BorrowBook(id);

      if (borrowBook == BookSearchStatus.CorrectFound)
         Console.WriteLine("You get book");
      else if (borrowBook == BookSearchStatus.NotFound)
         Console.WriteLine("Book not found");
      else
         Console.WriteLine("You can't borrow this book because it is currently in use");
   }
   
   void PrintProceessReturnBook()
   {
      var id = ReadString("Enter Book Id:");
      
      var returnBook = _serviceLibrary.ReturnBook(id);
      
      if (returnBook == BookSearchStatus.CorrectFound)
      {
         Console.WriteLine("You return book");
      }
      else if (returnBook == BookSearchStatus.NotFound)
      {
         Console.WriteLine("Book not found");
      }
      else 
         Console.WriteLine("You can't return this book because it is currently avaible");
   }

   void PrintBooksByTitle()
   {
      var title = ReadString("Enter Book Title:");
      
      var booksByTitle = _serviceLibrary.GetBooksByTitle(title);
      
      if (booksByTitle.Count >= 1)
      {
         Console.WriteLine("Book title found");
         foreach (var book in booksByTitle)
         {
            Console.WriteLine(book.ToString());
         }
      }
      else Console.WriteLine("Book title not found");
   }

   void PrintBooksByAuthor()
   {
      var author = ReadString("Enter Author:");
      var booksByAuthor = _serviceLibrary.GetBooksByAuthor(author);
      
      if (booksByAuthor.Count >= 1)
      {
         Console.WriteLine("Book author found");
         foreach (var book in booksByAuthor)
         {
            Console.WriteLine(book.ToString());
         }
      }
      else Console.WriteLine("Book title not found");
   }
   
   private string ReadString(string message)
   {
      Console.WriteLine(message);
      var line = Console.ReadLine(); 
      if (string.IsNullOrEmpty(line))
      {
         throw new ArgumentException("Text cannot be empty");
      }
      return line;
   }

   private int ReadInt(string message)
   {
      Console.WriteLine(message);
      if (!int.TryParse(Console.ReadLine(), out int input))
      {
         throw new Exception("Invalid year");
      }
      return input;
   }

   private decimal ReadDecimal(string message)
   {
      Console.WriteLine(message);
      if (!decimal.TryParse(Console.ReadLine(), out decimal price))
      {
         throw new Exception("Invalid price");
      }
      return price;
   }
}