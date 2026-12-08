namespace Task1;

public class Application
{
   private readonly InputReader inputReader;

   private bool ApplicationRunning = true;

   public Application(InputReader inputer)
   {
      inputReader = inputer;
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
                  inputReader.AddBook();
                  break;
               case 2:
                  inputReader.DeleteBook();
                  break;
               case 3:
                  inputReader.PrintAllBooks();
                  break;
               case 4:
                  inputReader.PrintProceessGetBook();
                  break;
               case 5:
                  inputReader.PrintProceessReturnBook();
                  break;
               case 6:
                  inputReader.PrintBooksByAuthor();
                  break;
               case 7:
                  inputReader.PrintBooksByTitle();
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