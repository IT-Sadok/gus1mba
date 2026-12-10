namespace Task1;

public class Application
{
   private readonly ConsoleCommandHandler _consoleCommandHandler;

   private bool _applicationRunning = true;

   public Application(ConsoleCommandHandler inputer)
   {
      _consoleCommandHandler = inputer;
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
      _consoleCommandHandler.AddBook();
   }

   void PrintDeleteBook()
   {
      if (_consoleCommandHandler.DeleteBook())
      {
         Console.WriteLine("\nBook deleted");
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
      Console.WriteLine("\nEnter Book Id:");
      
      var borrowBook = _consoleCommandHandler.BorrowBook();

      if (borrowBook == BookSearchStatus.CorrectFound)
         Console.WriteLine("You get book");
      else if (borrowBook == BookSearchStatus.NotFound)
         Console.WriteLine("Book not found");
      else
         Console.WriteLine("You can't borrow this book because it is currently in use");
   }
   
   void PrintProceessReturnBook()
   {
      Console.WriteLine("\nEnter Book Id:");
      
      var returnBook = _consoleCommandHandler.ReturnBook();
      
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
      Console.WriteLine("\nEnter Book Title:");
      
      var booksByTitle = _consoleCommandHandler.GetBooksByTitle();
      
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
      var booksByAuthor = _consoleCommandHandler.GetBooksByAuthor();
      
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
}