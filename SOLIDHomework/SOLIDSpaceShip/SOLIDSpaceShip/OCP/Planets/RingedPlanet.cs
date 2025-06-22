namespace SOLIDSpaceShip.OCP;

public class RingedPlanet : Planet
{
    public int Rings { get; set; }

    public RingedPlanet(string name, int rings) : base(name)
    {
        Rings = rings;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Planet : {Name}, Rings : {Rings}.");
    }
}