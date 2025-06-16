namespace BasePatterns.factory;

public abstract class SpaceShip
{
    public abstract void Launch();
}

public class Explorer : SpaceShip
{
    public override void Launch()
    {
        Console.WriteLine("Explorer Launch");
    }
}

public class Fighter : SpaceShip
{
    public override void Launch()
    {
        Console.WriteLine("Fighter Launch");
    }
}

public class Cargo : SpaceShip
{
    public override void Launch()
    {
        Console.WriteLine("Cargo Launch");
    }
}

public interface ISpaceFactory
{
    SpaceShip CreateShip();
}

public class ExplorerFactory : ISpaceFactory
{
    public SpaceShip CreateShip()
    {
        return new Explorer();
    }
}

public class CargoFactory : ISpaceFactory
{
    public SpaceShip CreateShip()
    {
        return new Cargo();
    }
}

public class FighterFactory : ISpaceFactory
{
    public SpaceShip CreateShip()
    {
        return new Fighter();
    }
}

