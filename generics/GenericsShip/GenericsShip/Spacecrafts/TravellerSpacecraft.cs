namespace GenericsShip;

public class TravellerSpacecraft : Spacecraft
{
    public TravellerSpacecraft(string callsign)
    {
        Callsign = callsign;
    }
    
    public override string ToString()
    {
        return $"Traveller Spacecraft - {Callsign}";
    }
}