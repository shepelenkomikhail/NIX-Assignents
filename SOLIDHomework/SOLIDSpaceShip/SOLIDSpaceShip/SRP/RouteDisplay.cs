namespace SOLIDSpaceShip;

public class RouteDisplay
{
    private string _planetName;
    private double _travelTime;

    public RouteDisplay(string planetName, double travelTime)
    {
        _planetName = planetName;
        _travelTime = travelTime;
    }
    
    public void ShowRouteInfo(string planetName, double travelTime)
    {
        Console.WriteLine($"Destination : [{planetName}]");
        Console.WriteLine($"Estimated travel time : {travelTime} hours");
    }  
}