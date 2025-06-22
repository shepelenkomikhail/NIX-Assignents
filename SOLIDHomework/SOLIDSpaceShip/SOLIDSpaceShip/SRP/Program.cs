namespace SOLIDSpaceShip;

class Program
{
    private static double distanceToMars = 225000000;
    private static double spaceshipSpeed = 50000;
    private static string destinationPlanet = "Mars";
    private static  double travelTime;
    
    private static FlightCalculator flightCalculator = new FlightCalculator(distanceToMars, spaceshipSpeed);
    private static RouteDisplay routeDisplay = new RouteDisplay(destinationPlanet, travelTime);
    
    // static void Main(string[] args)
    // {
    //     travelTime = flightCalculator.CalculateTravelTime(distanceToMars, spaceshipSpeed);
    //     routeDisplay.ShowRouteInfo(destinationPlanet, travelTime);
    // }
}