namespace MissionControl;

public interface IDateTimeProvider
{
    DayOfWeek GetDayOfWeek();
}
    
public class MissionControl
{
    private readonly IDateTimeProvider _dateTimeProvider;

    public List<Spaceship> MaintainedShips { get; set; } = new List<Spaceship>();

    public MissionControl(IDateTimeProvider dateTimeProvider)
    {
        _dateTimeProvider = dateTimeProvider;
    }

    public string LaunchShip(ILaunchable ship, int fuelLevel, string destination)
    {
        DayOfWeek day = _dateTimeProvider.GetDayOfWeek();

        if (day == DayOfWeek.Sunday)
        {
            return "We don't work on Sundays";
        }

        bool ready = ship.PrepareLaunch(fuelLevel, destination);

        if (!ready)
        {
            return "Ship is not in a state to be launched";
        }

        return $"Launching {ship.Name}";
    }

    public void ShipMaintanence(Spaceship ship)
    {
        bool shipOk = ship.PerformSystemCheck();
        if (shipOk)
        {
            MaintainedShips.Add(ship);
        }
    }
}
