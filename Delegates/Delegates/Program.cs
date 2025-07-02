namespace Delegates;

class Program
{
    private static void StartEngine(string engineType)
    {
        Console.WriteLine($"Starting the {engineType} engine...");
    }

    private static string ScanPlanet(string planetName)
    {
        return $"{planetName} - scanning is complete";
    }

    private static void StartEngine()
    {
        Console.WriteLine("Starting engine...");
    }

    private static void LandOnPlanet()
    {
        Console.WriteLine("Landing on the planet...");
    }
    
    private static string LandOnPlanet(string planetName)
    {
        return $"Landing on the {planetName}...";
    }

    private static void SendSignalToEarth()
    {
        Console.WriteLine("Sending signal to the earth...");
    }

    private static string ExperimentOnMars(int experimentNumber)
    {
        return $"Result for {experimentNumber} experiment is ready!";
    }
    
    private static string ExperimentOnVenus(int experimentNumber)
    {
        return $"Result for {experimentNumber} experiment is ready!";
    }
    
    private static string ExperimentOnJupiter(int experimentNumber)
    {
        return $"Result for {experimentNumber} experiment is ready!";
    }

    private static string AnalyzeSamples(int amountOfSamples)
    {
        return $"Analyzing {amountOfSamples} samples completed.";
    }
    
    static void Main(string[] args)
    {
        //Task1
        Action<string> print = StartEngine;
        Console.WriteLine("--------------Task1--------------");
        print("ion");
        
        //Task2
        Func<string, string> scan = ScanPlanet;
        string res = scan("Mars");
        Console.WriteLine("--------------Task2--------------");
        Console.WriteLine(res);
        
        //Task3
        Action communicate;
        
        communicate = SendSignalToEarth;
        communicate += LandOnPlanet;
        communicate += SendSignalToEarth;
        
        Console.WriteLine("--------------Task3--------------");
        communicate();
        
        //Task4
        Func<int, string> experimentOnMars = ExperimentOnMars;
        Func<int, string> experimentOnVenus = ExperimentOnVenus;
        Func<int, string> experimentOnJupiter = ExperimentOnJupiter;
        
        string marsResult = experimentOnMars(1);
        string venusResult = experimentOnVenus(2);
        string jupiterResult = experimentOnJupiter(3);
        
        Console.WriteLine("--------------Task4--------------");
        Console.WriteLine(marsResult);
        Console.WriteLine(venusResult);
        Console.WriteLine(jupiterResult);
        
        //Task5
        Action startEngine = StartEngine;
        Func<string, string> landingOnMars = LandOnPlanet;
        Func<string, string> scanMars = ScanPlanet;
        Func<int, string> analyzeSamples = AnalyzeSamples;
        Action sendSignalToEarth = SendSignalToEarth;

        startEngine();
        landingOnMars("Mars");
        scanMars("Mars");
        analyzeSamples(5);
        sendSignalToEarth();
    }
}