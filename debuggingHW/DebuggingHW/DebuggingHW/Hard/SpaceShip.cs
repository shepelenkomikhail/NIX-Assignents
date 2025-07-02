namespace DebuggingHW;

public class SpaceShip
{
    public string Name { get; }

    public SpaceShip(string name)
    {
        Name = name;
    }

    public void Launch()
    {
        Console.WriteLine($"{Name} has launched.");
    }
}