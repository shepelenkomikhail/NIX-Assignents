using SOLIDSpaceShip.ISP.Interfaces;

namespace SOLIDSpaceShip.ISP;

public class DroneRobot : IFlyable
{
    public void Fly()
    {
        Console.WriteLine("\" DroneRobot \" to the console. is patrolling the \" area .\"");
    }
}