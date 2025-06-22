using SOLIDSpaceShip.ISP.Interfaces;

namespace SOLIDSpaceShip.ISP;

public class ResearchRobot : IFlyable, IAnalyzable
{
    public void Fly()
    {
        Console.WriteLine("\" ResearchRobot \" to the console is flying this the next planet .\"");
    }

    public void Analyze()
    {
        Console.WriteLine("\" ResearchRobot is analyzing \" samples .\"");
    }
}