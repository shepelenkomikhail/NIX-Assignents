namespace SOLIDSpaceShip.OCP;

public class GasGiant : Planet
{
   public double Diameter { get; set; }

   public GasGiant(string name, double diameter) : base(name)
   {
      Diameter = diameter;
   }

   public override void DisplayInfo()
   {
      Console.WriteLine($"Planet : {Name}, Diameter (km) : {Diameter}.");
   }
}