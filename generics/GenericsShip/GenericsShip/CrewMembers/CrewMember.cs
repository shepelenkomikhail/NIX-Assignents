namespace GenericsShip;

public abstract class CrewMember : IProductivity
{
    public string Name { get; init; }
    
    public abstract string GetIdString();
    
    public double SpaceEfficiency {get; set;}
    public double ShipEfficiency {get; set;}
    public double PlanetEfficiency {get; set;}

    public CrewMember(string name, double spaceEfficiency, double shipEfficiency, double planetEfficiency)
    {
        Name = name;
        SpaceEfficiency = spaceEfficiency;
        ShipEfficiency = shipEfficiency;
        PlanetEfficiency = planetEfficiency;
    }

    public override string ToString()
    {
        return $"{Name} - {GetIdString()} - {SpaceEfficiency} - {ShipEfficiency} - {PlanetEfficiency}";
    }
}