namespace GenericsShip;

public class Colonist : CrewMember
{
    public string Id { get; init; }
    
    public Colonist(string name, string id, double spaceEfficiency, double shipEfficiency, double planetEfficiency)
        : base(name, spaceEfficiency, shipEfficiency, planetEfficiency)
    {
        Id = id;
    }

    public override string GetIdString() => Id;
}