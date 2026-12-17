namespace Task1;

public class SimulationThread
{
    public async Task RunSimulation(IService service)
    {
        Console.WriteLine("Simulating simulation");
        
        var tasks = Enumerable.Range(1, 100).Select(i => Task.Run(()=>service.ChangeBookInformationByIdBook("3", "IT 2027", "Dmytro", 2005,2027)));
        string[] result = await Task.WhenAll(tasks);
        
        int counterCorrect = result.Count(a => a == "Correct");
        int counterError = result.Count(a => a == "Error");
        
        Console.WriteLine($" Correct: {counterCorrect}");
        Console.WriteLine($" Error: {counterError}");
    }
    
    
    
}