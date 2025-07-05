namespace MerchantsWorkshop;

public class Galley : Merchants, ISelfDesignationble
{
    public bool AvailableDryCargoHold { get; init; }
    public int NumberShelfForGun { get; set; }
    public string FleetAffiliation { get; set; }
    
    public Galley(string shipName, int holdVolume, int crewSize, int costPerCargoUnit, 
        bool availableDryCargoHold, int numberShelfForGun, string fleetAffiliation)
        : base(shipName, holdVolume, crewSize, costPerCargoUnit)
    {
        AvailableDryCargoHold = availableDryCargoHold;
        NumberShelfForGun = numberShelfForGun;
        FleetAffiliation = fleetAffiliation;
    }

    public void MoveLeft()
    {
        Console.WriteLine($"{ShipName} is moving left...");
    }

    public void MoveRight()
    {
        Console.WriteLine($"{ShipName} is moving right...");
    }

    public void SelfDesignation()
    {
        Console.WriteLine($"{ShipName} is doing self designation...");
    }
    
    public override void ShipMovement()
    {
        Console.WriteLine($"{ShipName} of the {FleetAffiliation} is starting movement in formation...");
    }
    
    public override void MapMovement()
    {
        Console.WriteLine($"{ShipName} is coordinating map movement with other {FleetAffiliation} ships...");
    }
    
    public override void PayToPirates()
    {
        Console.WriteLine($"{ShipName} is firing warning shots from {NumberShelfForGun} gun shelves at pirates...");
    }
}
