using SOLIDSpaceShip.DIP.Systems;

namespace SOLIDSpaceShip.DIP;

public class Programm
{
    static void Main(string[] args)
    {
        List<ISystem> systems = new List<ISystem>();
        
        systems.Add(new Engine());
        systems.Add(new Navigation());
        systems.Add(new Communication());
            
        CommandCenter commandCenter = new CommandCenter(systems);
        commandCenter.ExecuteAllCommands();
    }
}