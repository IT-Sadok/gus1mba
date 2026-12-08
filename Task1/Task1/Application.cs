namespace Task1;

public class Application
{
   private readonly ConsoleInputOutput _consoleInputOutput;

   private bool ApplicationRunning = true;

   public Application(ConsoleInputOutput inputer)
   {
      _consoleInputOutput = inputer;
   }
   public void StartApplication()
   {
      while (ApplicationRunning)
      {
         PrintTitleText();
         if (!Int32.TryParse(Console.ReadLine(), out int startApp))
         {
            Console.WriteLine("Please enter a valid number");
         }
         else
         {

            switch (startApp)
            {
               case 1:
                  _consoleInputOutput.PrintAddBook();
                  break;
               case 2:
                  _consoleInputOutput.PrintDeleteBook();
                  break;
               case 3:
                  _consoleInputOutput.PrintAllBooks();
                  break;
               case 4:
                  _consoleInputOutput.PrintProceessGetBook();
                  break;
               case 5:
                  _consoleInputOutput.PrintProceessReturnBook();
                  break;
               case 6:
                  _consoleInputOutput.PrintBooksByAuthor();
                  break;
               case 7:
                  _consoleInputOutput.PrintBooksByTitle();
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
      Console.Write("1 - Add Book \n2 - Remove Book \n3 - View Books  \n4 - Get Book \n5 - Return Book \n6 - Find Book Author \n7 - Find Book Title \n0 - End app \nEnter your choice:");
   }
}