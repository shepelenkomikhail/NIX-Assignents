using SpacePractice.Hangar;

namespace SpacePractice.Hangar;

public class Program
{
    static void Main()
    {
        CargoShip cargoShip = new CargoShip("CargoShip");
        ExplorationShip explorationShip = new ExplorationShip("ExplorationShip");
        BattleShip battleShip = new BattleShip("BattleShip");
        
        List<SpaceShip> spaceShips = new List<SpaceShip>();
        spaceShips.Add(explorationShip);
        spaceShips.Add(battleShip);
        spaceShips.Add(cargoShip);
    
        foreach (SpaceShip spaceShip in spaceShips)
        {
            spaceShip.GoOnMission();
        }
        
        ExplorationShipFactory explorationShipFactory = new ExplorationShipFactory();
        CargoShipFactory cargoShipFactory = new CargoShipFactory();
        ReeferShipFactory reeferShipFactory = new ReeferShipFactory();
        BulkCarrierShipFactory bulkCarrierShipFactory = new BulkCarrierShipFactory();
        DeepSpaceExplorationShipFactory deepSpaceExplorationShipFactory = new DeepSpaceExplorationShipFactory();
        SmallRangeExplorationShipFactory smallRangeExplorationShipFactory = new SmallRangeExplorationShipFactory();
        
        SpaceStation spaceStation = new SpaceStation();
        spaceStation.LaunchMission(explorationShipFactory);
        spaceStation.LaunchMission(cargoShipFactory);
        spaceStation.LaunchMission(reeferShipFactory);
        spaceStation.LaunchMission(bulkCarrierShipFactory);
        spaceStation.LaunchMission(deepSpaceExplorationShipFactory);
        spaceStation.LaunchMission(smallRangeExplorationShipFactory);

        foreach (var ship in spaceStation.ShipHangar)
        {
            Console.WriteLine(ship.GetType());
        }
        
        spaceStation.HangarShipsActions();
    }
}