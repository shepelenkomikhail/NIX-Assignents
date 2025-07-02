namespace SpacePractice.SpaceShipFactories;

public class ExplorationShip : SpaceShip
{
    public ExplorationShip(string name) : base(name){}

    public override void GoOnMission()
    {
        Console.WriteLine("Exploration ship is going to exploration");
    }
}