namespace Task1;

public class Application
{
   public readonly InputReader inputReader;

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
                  inputReader.GetAllBooks();
                  break;
               case 4:
                  inputReader.ProceessGetBook();
                  break;
               case 5:
                  inputReader.ProceessReturnBook();
                  break;
               case 6:
                  inputReader.GetAllBookAuthors();
                  break;
               case 7:
                  inputReader.GetAllBookTitles();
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
      Console.Write(@"
1 - Add Book
2 - Remove Book
3 - View Books
4 - Get Book
5 - Return Book
6 - Find Book Author
7 - Find Book Title
0 - End app

Enter your choice:
");
    
    
   }
}