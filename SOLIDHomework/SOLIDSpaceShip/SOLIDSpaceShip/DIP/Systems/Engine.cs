namespace SOLIDSpaceShip.DIP.Systems;

public class Engine : ISystem
{
    public void ExecuteCommand()
    {
        Console.WriteLine("Engine is activated ! Boosting power...");
    }
}