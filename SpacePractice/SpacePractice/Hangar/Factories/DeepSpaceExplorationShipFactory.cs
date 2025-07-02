namespace SpacePractice.Hangar;

public class DeepSpaceExplorationShipFactory : ISpaceShipFactory
{
    public SpaceShip CreateSpaceShip()
    {
        return new DeepSpaceExplorationShip("DeepSpaceExplorationShip");
    }
}