namespace MerchantsWorkshop;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Testing Merchant Ships\n");

        var titan = new Titan("Titan-X1", 5000, 25, 150, true, 8000, true);
        Console.WriteLine($"Ship: {titan.ShipName}, Hold Volume: {titan.HoldVolume}, Crew: {titan.CrewSize}");
        Console.WriteLine($"Bulk Cargo Available: {titan.AvailableBulkCargo}, Fuel Capacity: {titan.FuelTankCapacity}, Animal Hold: {titan.AvailableAnimalHold}");
        titan.ShipMovement();
        titan.MoveAlongMainDiagonal();
        titan.SelfDesignation();
        titan.FireFromCannon();
        titan.PayToPirates();
        Console.WriteLine();

        var galeas = new Galeas("Galeas-G7", 3000, 15, 100, true, 2000, 8);
        Console.WriteLine($"Ship: {galeas.ShipName}, Hold Volume: {galeas.HoldVolume}, Crew: {galeas.CrewSize}");
        Console.WriteLine($"Dry Cargo Hold: {galeas.AvailableDryCargoHold}, Capacity: {galeas.DryCargoHoldCapacity}, Container Fastenings: {galeas.NumberOfExternalContainerFastenings}");
        galeas.ShipMovement();
        galeas.MoveUp();
        galeas.MoveDown();
        galeas.SelfDesignation();
        Console.WriteLine();

        var galley = new Galley("Galley-S3", 2000, 12, 80, true, 15, "Northern Fleet");
        Console.WriteLine($"Ship: {galley.ShipName}, Hold Volume: {galley.HoldVolume}, Crew: {galley.CrewSize}");
        Console.WriteLine($"Dry Cargo Hold: {galley.AvailableDryCargoHold}, Gun Shelves: {galley.NumberShelfForGun}, Fleet: {galley.FleetAffiliation}");
        galley.ShipMovement();
        galley.MoveLeft();
        galley.MoveRight();
        galley.SelfDesignation();
        Console.WriteLine();

        var caravel = new Caravel("Caravel-C5", 1500, 10, 120, true, 50, 5000);
        Console.WriteLine($"Ship: {caravel.ShipName}, Hold Volume: {caravel.HoldVolume}, Crew: {caravel.CrewSize}");
        Console.WriteLine($"Passenger Hold: {caravel.AvailablePassengersHold}, Passengers: {caravel.NumberOfPassengers}, Fuel: {caravel.FuelTankCapacity}");
        caravel.ShipMovement();
        caravel.MovementAlongRoute();
        caravel.WakeUpCrew();
        caravel.PutToSleepCrew();
        Console.WriteLine();

        var schooner = new Schooner("Schooner-R2", 2500, 18, 90, true, 1000, 6000);
        Console.WriteLine($"Ship: {schooner.ShipName}, Hold Volume: {schooner.HoldVolume}, Crew: {schooner.CrewSize}");
        Console.WriteLine($"Refrigerator: {schooner.AvailableRefrigerator}, Refrigerator Volume: {schooner.HoldVolumeRefrigerator}, Fuel: {schooner.FuelTankCapacity}");
        schooner.ShipMovement();
        schooner.MoveAlongSecondaryDiagonal();
        schooner.SelfDesignation();
        schooner.FireFromCannon();
        
        Console.WriteLine("\nAll ships tested successfully!");
    }
}