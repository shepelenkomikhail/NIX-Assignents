namespace ConsoleApp1.Entities;

public abstract class Ship
{
    public string Name {get; set;}
    public string Manufacturer {get; set;}
    public int Speed {get; set;}
    
    public static int NumberOfShips {get; set;}

    public Ship()
    {
        NumberOfShips++;
    }
}