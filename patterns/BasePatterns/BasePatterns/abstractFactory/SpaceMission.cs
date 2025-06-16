namespace BasePatterns.abstractFactory;

public class SpaceMission
{
    private static void RunMission(ISpaceFactory factory)
    {
        SpaceShip ship = factory.CreateShip();
        ship.Launch();
        
        Crew crew = factory.CreateCrew();
        crew.Report();
    }

    static void Main(string[] args)
    {
        StarFleetFactory fleetFactory = new StarFleetFactory();
        RunMission(fleetFactory);
        
        Console.WriteLine("--------------------------");
    
        GalacticEmpireFactory galacticEmpireFactory = new GalacticEmpireFactory();
        RunMission(galacticEmpireFactory);
    }
}