namespace SOLIDSpaceShip.OCP;

public abstract class Planet
{
    public string Name { get; }

    public Planet(string name)
    {
        Name = name;
    }

    public abstract void DisplayInfo();
    
}