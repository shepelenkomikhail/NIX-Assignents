namespace SpacePractice.Hangar;

public class SpaceStation
{
    public List<SpaceShip> ShipHangar = new List<SpaceShip>();
    
    public void LaunchMission(ISpaceShipFactory factory)
    {
        SpaceShip ship = factory.CreateSpaceShip();
        ShipHangar.Add(ship);
        ship.GoOnMission();
    }

    public void HangarShipsActions()
    {
        foreach (SpaceShip ship in ShipHangar)
        {
            switch (ship)
            {
                case CargoShip cargoShip:
                    cargoShip.LoadCargo();
                    break;
                case ExplorationShip explorationShip:
                    explorationShip.Explore();
                    break;
                case BattleShip battleShip:
                    Console.WriteLine("BattleShip is waiting for orders....");
                    break;
            }
        }
    }
}