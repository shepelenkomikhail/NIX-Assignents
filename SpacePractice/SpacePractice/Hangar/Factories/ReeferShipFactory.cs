namespace SpacePractice.Hangar;

public class ReeferShipFactory : ISpaceShipFactory
{
    public SpaceShip CreateSpaceShip()
    {
        return new ReeferShip("ReeferShip");
    }
}