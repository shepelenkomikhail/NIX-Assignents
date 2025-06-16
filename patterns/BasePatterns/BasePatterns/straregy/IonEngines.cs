namespace BasePatterns.straregy;

public interface IFlightStrategy
{
    void Fly();
}

public class Hyperjump : IFlightStrategy
{
    public void Fly()
    {
        Console.WriteLine("Hyperjump");
    }
}

public class GravityAssist: IFlightStrategy
{
    public void Fly()
    {
        Console.WriteLine("GravityAssist");
    }
}

public class IonEngines: IFlightStrategy
{
    public void Fly()
    {
        Console.WriteLine("IonEngines");
    }
}

public class SpaceShip
{
    private IFlightStrategy _flightStrategy;
    
    public void SetFlightStrategy(IFlightStrategy flightStrategy)
    {
        _flightStrategy = flightStrategy;
    }

    public void Fly()
    {
        _flightStrategy.Fly();
    }
}