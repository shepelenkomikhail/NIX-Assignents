namespace SpacePractice.SpaceShipFactories;

public class SpaceStation
{
    public void LaunchMission(ISpaceShipFactory factory)
    {
        SpaceShip ship = factory.CreateSpaceShip();
        ship.GoOnMission();
    }
}