namespace BasePatterns.straregy;

public class SpaceMission
{
     static void Main(string[] args)
     {
         SpaceShip ship = new SpaceShip();
         
         Console.WriteLine("Strategy - Hyperjump");
         ship.SetFlightStrategy(new Hyperjump());
         ship.Fly();
         
         Console.WriteLine("Changing flight strategy...");
         ship.SetFlightStrategy(new IonEngines());
         ship.Fly();
         
         Console.WriteLine("Changing flight strategy to Gravity Assist");
         ship.SetFlightStrategy(new GravityAssist());
         ship.Fly();
     }
}