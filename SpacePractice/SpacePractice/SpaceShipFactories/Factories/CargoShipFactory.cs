namespace SpacePractice.SpaceShipFactories;

public class CargoShipFactory : ISpaceShipFactory
{
    public SpaceShip CreateSpaceShip()
    {
        return new CargoShip("CargoShip");
    } 
}