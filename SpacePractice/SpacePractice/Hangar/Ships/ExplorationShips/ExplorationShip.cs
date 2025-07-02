namespace SpacePractice.Hangar;

public class ExplorationShip : SpaceShip
{
    public ExplorationShip(string name) : base(name){}

    public override void GoOnMission()
    {
        Console.WriteLine("Exploration ship is going to exploration");
    }

    public void Explore()
    {
        Console.WriteLine("Exploring.....");
    }
}