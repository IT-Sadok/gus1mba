using System.ComponentModel;
using Task1;

ILibrary repository = new JSONRepository("books.json");
var library = new ServiceLibrary(repository);
var inputReader = new InputReader(library);
var app = new Application(inputReader);

app.StartApplication();
    

