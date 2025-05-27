using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Missions;

public class Mission
{
    public string Name {get; set;}
    public List<IExplore> Explorers;
    
    public Mission()
    {
        Explorers = new List<IExplore>();
    }
    
}