using System.Runtime.InteropServices;

namespace GenericsShip;

public class Equipment : IProductivity
{
    public string InventoryNumber {get; init;}
    
    public double SpaceEfficiency {get; set;}
    public double ShipEfficiency {get; set;}
    public double PlanetEfficiency {get; set;}

    public Equipment(string inventoryNumber, double shipEfficiency, double planetEfficiency, double spaceEfficiency)
    {
        InventoryNumber = inventoryNumber;
        ShipEfficiency = shipEfficiency;
        PlanetEfficiency = planetEfficiency;
        SpaceEfficiency = spaceEfficiency;
    }
    
    public override string ToString()
    {
        return $"{InventoryNumber} {SpaceEfficiency} {ShipEfficiency} {PlanetEfficiency}";
    }
}