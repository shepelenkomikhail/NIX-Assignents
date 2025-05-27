using ConsoleApp1.Entities;
using ConsoleApp1.Missions;

namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        ExplorerShip explorer1 = new ExplorerShip
        {
            Name = "Explorer 1",
            Manufacturer = "Galaxy",
            Speed = 120,
            SerialNumber = "EXP-001"
        };
        
        PilotCrew pilot1 = new PilotCrew
        {
            Name = "Pilot 1",
            Rank = "Captain",
            Status = "Active",
            Password = "strongPassword"
        };;

        CargoShip cargo1 = new CargoShip
        {
            Name = "Cargo 1",
            Manufacturer = "Galaxy",
            Speed = 90
        };
        
        EngineerCrew engineer1 = new EngineerCrew
        {
            Name = "Engineer 1",
            Rank = "Chief Engineer",
            Status = "Active"
        };
        
        Mission mission1 = new Mission();
        mission1.Name = "Mission to Mars";
        
        cargo1.LoadCargo();
        
        engineer1.Maintain();
        engineer1.Repair();
        
        explorer1.Explore();
        explorer1.GatherData();
        
        pilot1.Explore();
        pilot1.GatherData();

        string getDiscoverations(PilotCrew pilot, string password)
        {
            if (password == pilot.Password)
            {
                return pilot.Extraterrial ? "True" : "False";
            }
            return "Wrong password";
            
        }

        var result = getDiscoverations(pilot1, "strongPassword");
        Console.WriteLine("New Lands Found ? - " + result);
        
        MissionControl.Missions.Add(mission1);
        MissionControl.AddMission(explorer1, mission1);
        MissionControl.AddMission(pilot1, mission1);
        
        Console.WriteLine($"Total ships: {Ship.NumberOfShips}");
        Console.WriteLine($"Total crew: {Crew.NumberOfCrew}");
    
        MissionControl.ListAllMissions();
    }
}