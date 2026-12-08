using System.ComponentModel;
using Task1;

ILibrary repository = new JSONRepository("books.json");
var library = new ServiceLibrary(repository);
var consoleInputOutput = new ConsoleInputOutput(library);
var app = new Application(consoleInputOutput);

app.StartApplication();
    

