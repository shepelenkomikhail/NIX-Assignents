using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public class PilotCrew : Crew, IExplore
{
    private bool _extraterristrial = false;
    public string Password{ get; init; }
    
    public bool Extraterrial
    {
        get => _extraterristrial; 
        set => _extraterristrial = value;
    }
    
    public void Explore()
    {
        Console.WriteLine("Pilot is exploring the galaxy.");
    }
    
    public void GatherData()
    {
        Console.WriteLine("Pilot is gathering data from the galaxy.");
    }
}