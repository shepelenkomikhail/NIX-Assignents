namespace SOLIDSpaceShip.LSP;

public class Drone : Spacecraft
{
    public Drone(string name) : base(name){}

    private void HitTarget()
    {
        Console.WriteLine($"{Name} is hitting the target!");
    }
    
    public override void Act()
    {
        HitTarget();
    }
}