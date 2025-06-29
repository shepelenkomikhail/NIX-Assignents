namespace GenericsShip;

public class Spacer : CrewMember
{
    public int Id { get; init; }
    
    public Spacer(string name, int id, double spaceEfficiency, double shipEfficiency, double planetEfficiency)
        : base(name, spaceEfficiency, shipEfficiency, planetEfficiency)
    {
        Id = id;
    }

    
    public override string GetIdString() => Id.ToString();
}