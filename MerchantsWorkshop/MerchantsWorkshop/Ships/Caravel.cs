namespace MerchantsWorkshop;

public class Caravel : Merchants
{
    public bool AvailablePassengersHold { get; init; }
    public int NumberOfPassengers { get; set; }
    public int FuelTankCapacity { get; set; }
    
    public Caravel(string shipName, int holdVolume, int crewSize, int costPerCargoUnit, 
        bool availablePassengersHold, int numberOfPassengers, int fuelTankCapacity)
        : base(shipName, holdVolume, crewSize, costPerCargoUnit)
    {
        AvailablePassengersHold = availablePassengersHold;
        NumberOfPassengers = numberOfPassengers;
        FuelTankCapacity = fuelTankCapacity;
    }

    public void MovementAlongRoute()
    {
        Console.WriteLine($"{ShipName} is moving along route...");
    }

    public void WakeUpCrew()
    {
        Console.WriteLine($"{ShipName} is waking up crew...");
    }

    public void PutToSleepCrew()
    {
        Console.WriteLine($"{ShipName} is putting to sleep crew...");
    }
    
    public override void ShipMovement()
    {
        Console.WriteLine($"{ShipName} is starting smooth movement for passenger comfort...");
    }
    
    public override void MapMovement()
    {
        Console.WriteLine($"{ShipName} is plotting passenger-friendly routes on the map...");
    }
    
    public override void PayToPirates()
    {
        Console.WriteLine($"{ShipName} is paying extra to pirates to ensure passenger safety...");
    }
}
