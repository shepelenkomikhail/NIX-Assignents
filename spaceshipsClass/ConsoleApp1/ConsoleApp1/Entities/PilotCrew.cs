using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public class PilotCrew : Crew, IExplore
{
    public void Explore()
    {
        Console.WriteLine("Pilot is exploring the galaxy.");
    }
    
    public void GatherData()
    {
        Console.WriteLine("Pilot is gathering data from the galaxy.");
    }
}