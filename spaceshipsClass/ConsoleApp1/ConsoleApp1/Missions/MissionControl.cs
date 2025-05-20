using ConsoleApp1.Entities;
using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Missions;

public class MissionControl
{
    public static List<Mission> Missions = [];

    public static void AddMission(IExplore explorer, Mission mission)
    {
        Console.WriteLine("Adding mission to explore.");
        mission.Explorers.Add(explorer);
    }
    
    public static void ListAllMissions()
    {
        Console.WriteLine("Listing all missions:");
        foreach (var mission in Missions)
        {
            Console.WriteLine($"Mission: {mission.Name}");
            foreach (var explorer in mission.Explorers)
            {
                switch (explorer)
                {
                    case Ship ship: 
                        Console.WriteLine($"  Explorer Ship: {ship.Name} ({ship.Manufacturer})");
                        break;
                    case Crew crew:
                        Console.WriteLine($"  Explorer Crew: {crew.Name} ({crew.Rank})");
                        break;
                    default:
                        Console.WriteLine("  Unknown Explorer Type");
                        break;
                }
            }
        }
    }
}