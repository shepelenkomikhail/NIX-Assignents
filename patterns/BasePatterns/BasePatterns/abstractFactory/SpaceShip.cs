namespace BasePatterns.abstractFactory;

public abstract class SpaceShip
{
    public abstract void Launch();
}

public abstract class Crew
{
    public abstract void Report();
}

public class StarFleetShip : SpaceShip
{
    public override void Launch()
    {
        Console.WriteLine("StarFleetShip launched");
    }
}

public class GalacticEmpireShip : SpaceShip
{
    public override void Launch()
    {
        Console.WriteLine("GalacticEmpireShip launched");
    }
}

public class GalacticEmpireCrew : Crew
{
    public override void Report()
    {
        Console.WriteLine("GalacticEmpireCrew report");
    }
}

public class StarFleetCrew : Crew
{
    public override void Report()
    {
        Console.WriteLine("StarFleetCrew report");
    }
}

public interface ISpaceFactory
{
    SpaceShip CreateShip();
    Crew CreateCrew();
}

public class StarFleetFactory: ISpaceFactory
{
    public SpaceShip CreateShip()
    {
        return new StarFleetShip();
    }

    public Crew CreateCrew()
    {
        return new StarFleetCrew();
    }
}

public class GalacticEmpireFactory : ISpaceFactory
{
    public SpaceShip CreateShip()
    {
        return new GalacticEmpireShip();
    }

    public Crew CreateCrew()
    {
        return new GalacticEmpireCrew();
    }
}