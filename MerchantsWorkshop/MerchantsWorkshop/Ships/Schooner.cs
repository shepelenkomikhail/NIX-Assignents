namespace MerchantsWorkshop;

public class Schooner : Merchants, ISelfDesignationble, ICannonFirable
{
    public bool AvailableRefrigerator { get; init; }
    public int HoldVolumeRefrigerator { get; set; }
    public int FuelTankCapacity { get; set; }
    
    public Schooner(string shipName, int holdVolume, int crewSize, int costPerCargoUnit, 
        bool availableRefrigerator, int holdVolumeRefrigerator, int fuelTankCapacity)
        : base(shipName, holdVolume, crewSize, costPerCargoUnit)
    {
        AvailableRefrigerator = availableRefrigerator;
        HoldVolumeRefrigerator = holdVolumeRefrigerator;
        FuelTankCapacity = fuelTankCapacity;
    }

    public void MoveAlongSecondaryDiagonal()
    {
        Console.WriteLine($"{ShipName} is moving along secondary diagonal...");
    }

    public void SelfDesignation()
    {
        Console.WriteLine($"{ShipName} is doing self designation...");
    }

    public void FireFromCannon()
    {
        Console.WriteLine($"{ShipName} is firing from cannon...");
    }
    
    public override void ShipMovement()
    {
        Console.WriteLine($"{ShipName} is starting rapid movement to preserve refrigerated cargo...");
    }
    
    public override void MapMovement()
    {
        Console.WriteLine($"{ShipName} is plotting the fastest route on the map to deliver perishables...");
    }
    
    public override void PayToPirates()
    {
        Console.WriteLine($"{ShipName} is offering refrigerated goods to pirates as payment...");
    }
}
