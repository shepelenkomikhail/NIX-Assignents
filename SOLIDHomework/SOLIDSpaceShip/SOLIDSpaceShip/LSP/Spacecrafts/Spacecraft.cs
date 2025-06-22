namespace SOLIDSpaceShip.LSP;

public abstract class Spacecraft
{
    public string Name { get; }

    public Spacecraft(string name)
    {
        Name = name;
    }

    public void Launch()
    {
        Console.WriteLine($"{Name} is launching!");
    }

    public void Accelerate()
    {
        Console.WriteLine($"{Name} is acccelerating!");
    }
    
    public abstract void Act();
}