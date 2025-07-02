namespace SpacePractice.Hangar;

public class CargoShipFactory : ISpaceShipFactory
{
    public SpaceShip CreateSpaceShip()
    {
        return new CargoShip("CargoShip");
    } 
}