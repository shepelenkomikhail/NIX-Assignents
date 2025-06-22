namespace SOLIDSpaceShip.DIP;

public class Navigation : ISystem
{
    public void ExecuteCommand()
    {
        Console.WriteLine("Navigation system is operational ! Calculating route...");
    }
}