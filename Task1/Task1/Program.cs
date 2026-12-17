using Task1;

IRepositoryLibrary repository = new JSONRepository("books.json");
IService service = new ServiceLibrary(repository);
var app = new Application(service);

app.StartApplication();
    

