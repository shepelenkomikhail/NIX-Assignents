namespace MerchantsWorkshop;

public class Galeas : Merchants, ISelfDesignationble
{
    public bool AvailableDryCargoHold { get; init; }
    public int DryCargoHoldCapacity { get; set; }
    public int NumberOfExternalContainerFastenings { get; set; }
    
    public Galeas(string shipName, int holdVolume, int crewSize, int costPerCargoUnit, 
        bool availableDryCargoHold, int dryCargoHoldCapacity, int numberOfExternalContainerFastenings)
        : base(shipName, holdVolume, crewSize, costPerCargoUnit)
    {
        AvailableDryCargoHold = availableDryCargoHold;
        DryCargoHoldCapacity = dryCargoHoldCapacity;
        NumberOfExternalContainerFastenings = numberOfExternalContainerFastenings;
    }

    public void MoveUp()
    {
        Console.WriteLine($"{ShipName} is moving up...");
    }

    public void MoveDown()
    {
        Console.WriteLine($"{ShipName} is moving down...");
    }

    public void SelfDesignation()
    {
        Console.WriteLine($"{ShipName} is doing self designation...");
    }
    
    public override void ShipMovement()
    {
        Console.WriteLine($"{ShipName} is starting movement with containers secured...");
    }
    
    public override void MapMovement()
    {
        Console.WriteLine($"{ShipName} is plotting a container-friendly route on the map...");
    }
    
    public override void PayToPirates()
    {
        Console.WriteLine($"{ShipName} is offering empty containers to pirates as payment...");
    }
}
