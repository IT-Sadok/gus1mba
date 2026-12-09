using System.ComponentModel;
using Task1;

IRepositoryLibrary repository = new JSONRepository("books.json");
IService service = new ServiceLibrary(repository);
var consoleInputOutput = new ConsoleCommandHandler(service);
var app = new Application(consoleInputOutput);

app.StartApplication();
    

