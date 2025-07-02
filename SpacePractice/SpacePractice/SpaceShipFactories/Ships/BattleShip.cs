namespace SpacePractice.SpaceShipFactories;

public class BattleShip : SpaceShip
{
    public BattleShip(string name) : base(name){}

    public new void GoOnMission()
    {
        Console.WriteLine("Battle ship is going to FIGHT!");
    }
}