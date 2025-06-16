namespace BasePatterns.pattern;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Starting Mars mission...");
        MarsMission marsMission = new MarsMission();
        marsMission.StartMission();
        
        Console.WriteLine("Starting Deep Space mission...");
        DeepSpaceMission deepSpaceMission = new DeepSpaceMission();
        deepSpaceMission.StartMission();
        
        Console.WriteLine("Starting Tourist Mission...");
        TouristMission touristMission = new TouristMission();
        touristMission.StartMission();
    }
}