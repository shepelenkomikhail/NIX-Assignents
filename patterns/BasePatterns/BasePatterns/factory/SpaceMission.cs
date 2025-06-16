namespace BasePatterns.factory;

public class SpaceMission
{
     static void RunMission(ISpaceFactory factory)
    {
        var ship = factory.CreateShip();
        ship.Launch();
    }

    static void Main(string[] args)
    {
        ExplorerFactory factory = new ExplorerFactory();
        RunMission(factory);
        
       FighterFactory factoryFighter = new FighterFactory();
       RunMission(factoryFighter);
       
       CargoFactory factoryCargo = new CargoFactory();
       RunMission(factoryCargo);
    }
}