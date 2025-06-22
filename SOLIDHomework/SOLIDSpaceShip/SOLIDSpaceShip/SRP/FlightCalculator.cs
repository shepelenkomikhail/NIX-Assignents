namespace SOLIDSpaceShip;

public class FlightCalculator
{
    private double _distance;
    private double _speed;
    
    public FlightCalculator(double distance, double speed)
    {
        _distance = distance;
        _speed = speed;
    }
    
    public double CalculateTravelTime(double distance, double speed)
    {
        if(speed <= 0)
            throw new ArgumentException("Speed must be greater than zero");
        return distance / speed;
    } 
}