namespace MerchantsWorkshop;

public abstract class Merchants(string shipName, int holdVolume, int crewSize, int costPerCargoUnit)
{
    public string ShipName { get; init; } = shipName;
    public int HoldVolume { get; set; } = holdVolume;
    public int CrewSize { get; set; } = crewSize;
    public int CostPerCargoUnit { get; set; } = costPerCargoUnit;

    public virtual void ShipMovement()
    {
        Console.WriteLine($"{ShipName} is starting movement...");
    }

    public virtual void MapMovement()
    {
        Console.WriteLine($"{ShipName} is setting movement mode to Map Movement...");
    }

    public virtual void PayToPirates()
    {
        Console.WriteLine($"{ShipName} is paying to pirates to proceed...");
    }
}