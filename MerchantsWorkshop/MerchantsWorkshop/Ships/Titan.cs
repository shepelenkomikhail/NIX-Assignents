namespace MerchantsWorkshop;

public class Titan : Merchants, ISelfDesignationble, ICannonFirable
{
    public bool AvailableBulkCargo { get; init; }
    public int FuelTankCapacity { get; set; }
    public bool AvailableAnimalHold { get; init; }
    
    public Titan(string shipName, int holdVolume, int crewSize, int costPerCargoUnit, 
        bool availableBulkCargo, int fuelTankCapacity, bool availableAnimalHold)
        : base(shipName, holdVolume, crewSize, costPerCargoUnit)
    {
        AvailableBulkCargo = availableBulkCargo;
        FuelTankCapacity = fuelTankCapacity;
        AvailableAnimalHold = availableAnimalHold;
    }

    public void MoveAlongMainDiagonal()
    {
        Console.WriteLine($"{ShipName} is moving along main diagonal...");
    }

    public void FireFromCannon()
    {
        Console.WriteLine($"{ShipName} is firing from cannon...");
    }

    public void SelfDesignation()
    {
        Console.WriteLine($"{ShipName} is doing self designation...");
    }
    
    public override void ShipMovement()
    {
        Console.WriteLine($"{ShipName} is starting powerful movement with its large engines...");
    }
    
    public override void MapMovement()
    {
        Console.WriteLine($"{ShipName} is navigating the map using advanced radar systems...");
    }
    
    public override void PayToPirates()
    {
        Console.WriteLine($"{ShipName} is intimidating pirates with its size instead of paying...");
    }
}
