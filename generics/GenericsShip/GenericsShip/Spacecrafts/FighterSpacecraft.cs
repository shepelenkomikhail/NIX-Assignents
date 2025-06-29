namespace GenericsShip;

public class FighterSpacecraft : Spacecraft
{
    public FighterSpacecraft(string callsign)
    {
        Callsign = callsign;
    }
    
    public override string ToString()
    {
        return $"Fighter Spacecraft - {Callsign}";
    }
}