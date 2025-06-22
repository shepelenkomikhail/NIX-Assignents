namespace SOLIDSpaceShip.LSP;

public class Shuttle : Spacecraft
{
    public Shuttle(string name) : base(name){}

    private void Land()
    {
        Console.WriteLine($"{Name} is landing!");
    }

    public override void Act()
    {
        Land();
    }
}