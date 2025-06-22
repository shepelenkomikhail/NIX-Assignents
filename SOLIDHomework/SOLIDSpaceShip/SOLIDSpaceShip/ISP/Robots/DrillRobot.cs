using SOLIDSpaceShip.ISP.Interfaces;

namespace SOLIDSpaceShip.ISP;

public class DrillRobot : IDrillable
{
    public void Drill()
    {
        Console.WriteLine("\" DrillRobot \" to the console. is drilling the surface .\"");
    }
    
}