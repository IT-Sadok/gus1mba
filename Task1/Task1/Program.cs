using Task1;

bool app = true;

var library = new Library(new List<Book>() );

Book b1 = new Book("War", "Dmytro", 1998, 100, "1A");
Book b2 = new Book("Happy world", "Ivan", 1998, 100, "1B");
Book b3 = new Book("IT 2026", "Dmytro", 1998, 100, "1C");

library.Books.Add(b1);
library.Books.Add(b2);
library.Books.Add(b3);
    

while (true)
{
    App();
    var startApp = Int32.Parse(Console.ReadLine());

    switch (startApp)
    {
        case 1:
            library.AddBook();
            break;
        case 2:
            Console.WriteLine("Enter a book unique:");
            library.DeleteBook(Console.ReadLine());
            break;
        case 3:
            library.AllBooks();
            break;
        case 4:
            Console.WriteLine("Enter a book unique:");
            library.GetBook(Console.ReadLine());
            break;
        case 5:
            Console.WriteLine("Enter a book unique:");
            library.ReturnBook(Console.ReadLine());
            break;
        case 6:
            Console.WriteLine("Enter a book author:");
            library.FindBookAuthor(Console.ReadLine());
            break;
        case 7: 
            Console.WriteLine("Enter a book title:");
            library.FindBookTitle(Console.ReadLine());
            break;
    }
}

void App()
{
    Console.Write(@"
1 - Add Book
2 - Remove Book
3 - View Books
4 - Get Book
5 - Return Book
6 - Find Book Author
7 - Find Book Title
default - End app

Enter your choice:
");
    
    
}