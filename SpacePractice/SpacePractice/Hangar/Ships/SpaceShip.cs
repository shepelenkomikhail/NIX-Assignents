namespace SpacePractice.Hangar;

public abstract class SpaceShip
{
    private string Name { get; init; }

    public SpaceShip(string name)
    {
        Name = name;
    }
    
    public virtual void GoOnMission()
    {
        Console.WriteLine($"{Name} is going on mission");
    }
}