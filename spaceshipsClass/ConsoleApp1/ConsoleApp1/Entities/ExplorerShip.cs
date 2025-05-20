using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public class ExplorerShip : Ship, IExplore
{
    public void Explore()
    {
        Console.WriteLine("Explorer ship is exploring the galaxy.");
    }
    
    public void GatherData()
    {
        Console.WriteLine("Explorer ship is gathering data from the galaxy.");
    }
    
}