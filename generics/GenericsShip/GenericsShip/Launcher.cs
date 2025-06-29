namespace GenericsShip;

public class Launcher<T>
{
    public void Launch<TSpacecraft>(TSpacecraft craft) where TSpacecraft : ISpacecraft
    {
        Console.WriteLine($"{craft.Callsign}");
    }
}