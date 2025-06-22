namespace SOLIDSpaceShip.DIP.Systems;

public class Communication : ISystem
{
    public void ExecuteCommand()
    {
        Console.WriteLine("Communication system is online ! Sending messages...");
    }
}