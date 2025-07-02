namespace SpacePractice.Hangar;

public class SmallRangeExplorationShipFactory : ISpaceShipFactory
{
    public SpaceShip CreateSpaceShip()
    {
        return new SmallRangeExplorationShip("SmallRangeExplorationShip");
    }
}