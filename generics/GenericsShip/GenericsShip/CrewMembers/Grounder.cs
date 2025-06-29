namespace GenericsShip;

public class Grounder : CrewMember
{
    public double Id { get; init; }

    public Grounder(string name, double id, double spaceEfficiency, double shipEfficiency, double planetEfficiency)
        : base(name, spaceEfficiency, shipEfficiency, planetEfficiency)
    {
        Id = id;
    }
    
    public override string GetIdString() => Id.ToString();
}