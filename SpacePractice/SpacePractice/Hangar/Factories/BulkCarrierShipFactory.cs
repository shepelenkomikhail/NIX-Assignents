namespace SpacePractice.Hangar;

public class BulkCarrierShipFactory : ISpaceShipFactory
{
    public SpaceShip CreateSpaceShip()
    {
        return new BulkCarrierShip("BulkCarrierShipFactory");
    }
}