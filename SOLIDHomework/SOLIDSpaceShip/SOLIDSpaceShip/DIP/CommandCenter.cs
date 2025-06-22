namespace SOLIDSpaceShip.DIP;

public class CommandCenter
{
    private static List<ISystem> _systems = new List<ISystem>();

    public CommandCenter(List<ISystem> systems)
    {
        _systems = systems;
    }

    public void ExecuteAllCommands()
    {
        foreach (ISystem system in _systems)
        {
            system.ExecuteCommand();
        }
    }
}