using ConsoleApp1.Entities;
using ConsoleApp1.Missions;

namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        ExplorerShip explorer1 = new ExplorerShip();
        explorer1.Name = "Explorer 1";
        explorer1.Manufacturer = "Galaxy";
        explorer1.Speed = 1000;
        
        PilotCrew pilot1 = new PilotCrew();
        pilot1.Name = "Pilot 1";
        pilot1.Rank = "Captain";
        pilot1.Status = "Active";

        CargoShip cargo1 = new CargoShip();
        cargo1.Name = "Cargo 1";
        cargo1.Manufacturer = "Galaxy";
        cargo1.Speed = 500;
        
        EngineerCrew engineer1 = new EngineerCrew();
        engineer1.Name = "Engineer 1";
        engineer1.Rank = "Chief Engineer";
        engineer1.Status = "Active";
        
        Mission mission1 = new Mission();
        mission1.Name = "Mission to Mars";
        
        cargo1.LoadCargo();
        
        engineer1.Maintain();
        engineer1.Repair();
        
        explorer1.Explore();
        explorer1.GatherData();
        
        pilot1.Explore();
        pilot1.GatherData();
        
        MissionControl.Missions.Add(mission1);
        MissionControl.AddMission(explorer1, mission1);
        MissionControl.AddMission(pilot1, mission1);
        
        Console.WriteLine($"Total ships: {Ship.NumberOfShips}");
        Console.WriteLine($"Total crew: {Crew.NumberOfCrew}");
    
        MissionControl.ListAllMissions();
    }
}