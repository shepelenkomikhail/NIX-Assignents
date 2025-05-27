using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Entities;

public class ExplorerShip : Ship, IExplore
{
    private const int MaxExplorerSpeed = 200;
    
    private int _speed;
    public int Speed
    {
        get => _speed;
        set
        {
            if(value < MaxExplorerSpeed) _speed = value;
            else throw new ArgumentOutOfRangeException(nameof(Speed));
        }
    } 
    public void Explore()
    {
        Console.WriteLine("Explorer ship is exploring the galaxy.");
    }
    
    public void GatherData()
    {
        Console.WriteLine("Explorer ship is gathering data from the galaxy.");
    }
    
}