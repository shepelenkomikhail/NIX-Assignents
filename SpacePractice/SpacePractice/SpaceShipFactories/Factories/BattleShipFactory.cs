namespace SpacePractice.SpaceShipFactories;

public class BattleShipFactory : ISpaceShipFactory
{
    public SpaceShip CreateSpaceShip()
    {
        return new BattleShip("BattleShip");
    } 
}