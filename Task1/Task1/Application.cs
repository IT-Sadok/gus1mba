namespace Task1;

public class Application
{
   private readonly ConsoleCommandHandler _consoleCommandHandler;

   private bool ApplicationRunning = true;

   public Application(ConsoleCommandHandler inputer)
   {
      _consoleCommandHandler = inputer;
   }
   public void StartApplication()
   {
      while (ApplicationRunning)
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
                  ApplicationRunning = false;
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
      Console.Write("1 - Add Book \n2 - Remove Book \n3 - View Books  \n4 - Get Book \n5 - Return Book \n6 - Find Book Author \n7 - Find Book Title \n0 - End app \nEnter your choice:\n");
   }
   
   void PrintAddBook()
   {
      Console.WriteLine("Add Book");
      Console.WriteLine("Enter Title:");
      var title = _consoleCommandHandler.ReadString();
      Console.WriteLine("Enter Author:}");
      var author = _consoleCommandHandler.ReadString();
      Console.WriteLine("Enter Year: }");
      var year = _consoleCommandHandler.ReadInt();
      Console.WriteLine("Enter Price: }");
      var price = _consoleCommandHandler.ReadDecimal();
      Console.WriteLine("Enter Book Id: }");
      var bookId = _consoleCommandHandler.ReadString();
      _consoleCommandHandler.AddBook(title, author, year, price, bookId);
   }

   void PrintDeleteBook()
   {
      Console.WriteLine("Enter Book Id:");
      var bookId = _consoleCommandHandler.ReadString();
      if (_consoleCommandHandler.DeleteBook(bookId))
      {
         Console.WriteLine("Book deleted");
      }
      else
      {
         Console.WriteLine("Book not found");
      }
      
   }

   void PrintAllBooks()
   {
      foreach (var book in _consoleCommandHandler.GetAllBooks())
      {
         Console.WriteLine(book.ToString());
      }
   }

   void PrintBorrowBook()
   {
      Console.WriteLine("Enter Book Id:");
      var id = _consoleCommandHandler.ReadString();
      if (_consoleCommandHandler.BorrowBook(id) == BookSearchStatus.CorrectFound)
      {
         Console.WriteLine("You get book");
      }
      else if (_consoleCommandHandler.BorrowBook(id) == BookSearchStatus.NotFound)
      {
         Console.WriteLine("Book not found");
      }
      else 
         Console.WriteLine("You can't borrow this book because it is currently in use");
   }
   
   void PrintProceessReturnBook()
   {
      Console.WriteLine("Enter Book Id:");
      var id = _consoleCommandHandler.ReadString();
      if (_consoleCommandHandler.ReturnBook(id) == BookSearchStatus.CorrectFound)
      {
         Console.WriteLine("You return book");
      }
      else if (_consoleCommandHandler.ReturnBook(id) == BookSearchStatus.NotFound)
      {
         Console.WriteLine("Book not found");
      }
      else 
         Console.WriteLine("You can't return this book because it is currently avaible");
   }

   void PrintBooksByTitle()
   {
      Console.WriteLine("Enter Book Title:");
      var title = _consoleCommandHandler.ReadString();
      if (_consoleCommandHandler.GetBooksByTitle(title).Count >= 1)
      {
         Console.WriteLine("Book title found");
         foreach (var book in _consoleCommandHandler.GetBooksByTitle(title))
         {
            Console.WriteLine(book.ToString());
         }
      }
      else Console.WriteLine("Book title not found");
   }

   void PrintBooksByAuthor()
   {
      Console.WriteLine("Enter Book Author:");
      var author = _consoleCommandHandler.ReadString();
      if (_consoleCommandHandler.GetBooksByAuthor(author).Count >= 1)
      {
         Console.WriteLine("Book title found");
         foreach (var book in _consoleCommandHandler.GetBooksByAuthor(author))
         {
            Console.WriteLine(book.ToString());
         }
      }
      else Console.WriteLine("Book title not found");
   }
}