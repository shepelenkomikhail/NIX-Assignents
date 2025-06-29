namespace MissionControl;

public interface ILaunchable
{
    public string Name { get; set; }

    public bool 
        PrepareLaunch(int fuelLevel, string destination);
}
    
public class Spaceship : ILaunchable
{
    public static int MinimumFuelLevel { get; set; } = 50;

    public List<string> MissionDestinations = new List<string>();

    public string Name { get; set; }

    public bool PrepareLaunch(int fuelLevel, string destination)
    {
        if (fuelLevel < MinimumFuelLevel || !MissionDestinations.Contains(destination)) 
        { 
            return false;
        }
            
        return true;
    }

    public virtual bool PerformSystemCheck() 
    {
        //simulates checks taking a long time
        Thread.Sleep(5000);

        return true;
    }
}
