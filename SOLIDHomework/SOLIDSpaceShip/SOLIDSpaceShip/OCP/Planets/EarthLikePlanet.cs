namespace SOLIDSpaceShip.OCP;

public class EarthLikePlanet : Planet, IHabitable
{
    public string System { get; set; }

    public EarthLikePlanet(string name, string system) : base(name)
    {
        System = system;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Planet : {Name}, System: {System}.");
    }

    public void CheckHabitability()
    {
        Console.WriteLine($"Planet {Name} is in Habitable zone");
    }
}