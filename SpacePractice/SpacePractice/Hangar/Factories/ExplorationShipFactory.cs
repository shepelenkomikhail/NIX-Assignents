namespace SpacePractice.Hangar;

public class ExplorationShipFactory : ISpaceShipFactory
{
    public SpaceShip CreateSpaceShip()
    {
        return new ExplorationShip("ExplorationShip");
    }   
}