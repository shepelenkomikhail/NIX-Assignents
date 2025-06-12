using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPrinciples.SOLID_exercises
{
    public abstract class Planet
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public double Mass { get; set; }
        public double AvgTemperature { get; set; }

        public abstract void LandOn(Spaceship ship);
        
        public void display()
        {
            DisplayInfo displayInfo = new DisplayInfo();
            displayInfo.DisplayInfoBasics(this);
        }

    }

    public class DisplayInfo
    {
        public void DisplayInfoBasics(Planet planet)
        {
            Console.WriteLine($" Planet is called {planet.Name} and is of type: {planet.Type}");
        }
        public void DisplayInfoAll(Planet planet)
        {
            Console.WriteLine($"{planet.Name} info: Type: {planet.Type} -- Mass: {planet.Mass} -- AvgTmp: {planet.AvgTemperature}");
        }
    }

    public class SolidPlanet : Planet
    {
        public override void LandOn(Spaceship ship)
        {
            Console.WriteLine($"{ship.Name} is about to land on us!");    
        }
    }

    public class GasGiantPlanet : Planet
    {
        public override void LandOn(Spaceship ship)
        {
            Console.WriteLine($"{ship.Name} tries to, but can't land");
        }  
    }

    
    public class IceGiantPlanet : Planet
    {
        public override void LandOn(Spaceship ship)
        {
            Console.WriteLine($"{ship.Name} can land but it'll be slippery!");
        }  
    }

    #region utility
    public class Spaceship
    {
        public string Name { get; set; }

        public Spaceship(string name)
        {
            Name = name;
        }
    }
    #endregion
}
