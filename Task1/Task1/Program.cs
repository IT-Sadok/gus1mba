using Task1;

IRepositoryLibrary repository = new JSONRepository("books.json");
IService service = new ServiceLibrary(repository);
var app = new Application(service);
var simulation = new SimulationThread();
await simulation.RunSimulation(service);
app.StartApplication();
    

