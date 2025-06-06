namespace ConsoleApp2;

class Program
{
    static void Main(string[] args)
    {
        TerrestialPlanet earth = new TerrestialPlanet
        {
            Name = "Earth",
            Axis = 23,
            Mass = 5972200
        };

        Console.WriteLine("--- Terrestrial Planet ---");
        earth.Orbit();
        earth.Rotates();
        earth.InfoAboutMass();
        earth.Explore();
        earth.Habit();
        earth.Land();

        GasGiant jupiter = new GasGiant
        {
            Name = "Jupiter",
            Axis = 25,
            Mass = 189800
        };

        Console.WriteLine("\n--- Gas Giant ---");
        jupiter.Orbit();
        jupiter.Rotates();
        jupiter.InfoAboutMass();
        jupiter.Land();
        jupiter.Explore();
        jupiter.Land();
    }
}

interface IHabitable
{
    void Habit()
    {
        Console.WriteLine("Habitating the planet in basic way");    
    }
    
    void Land();
}

interface IExplorable
{
    void Explore();
    void Land();
}

abstract class Planet
{
    private string _name;
    public string Name
    {
        get => _name;
        init => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Name cannot be empty") : value;
    }
    
    public int Axis { get; init; }
    public int Mass { get; init; }

    public virtual void Orbit()
    {
        Console.WriteLine($"{Name} orbits an unknown star");   
    }
    
    public virtual void Rotates()
    {
        Console.WriteLine($"{Name} rotates an {Axis} axis");   
    }

    public virtual void InfoAboutMass()
    {
        Console.WriteLine($"{Name} mass is {Mass} kg");   
    }
}

class TerrestialPlanet : Planet, IHabitable, IExplorable
{
    public override void Orbit()
    {
        Console.WriteLine($"{Name} orbits the Sun");
    }

    public void Habit()
    {
        Console.WriteLine("This planet is already inhabited!");
    }

    public void Explore()
    {
        Console.WriteLine($"Exploring the Terrestial Planet {Name}");
    }

    public void Land()
    {
        Console.WriteLine($"Landing on {Name}");
    }
}

class GasGiant : Planet, IHabitable, IExplorable
{
    public override void Orbit()
    {
        Console.WriteLine($"{Name} orbits the Teegarden's Star");
    }

    public override void Rotates()
    {
        Console.WriteLine("WHEEEEEE");
    }

    public override void InfoAboutMass()
    {
        Console.WriteLine("Gas Giants are sensitive about their mass");
    }

    private bool isExploring = false;
    
    public void Explore()
    {
        isExploring = true;
        Console.WriteLine($"Exploring the Gas Giant {Name}");
    }

    public void Land()
    {
        if (isExploring)
        {
            Console.WriteLine("Exploring this Gas Giant");
        }
        else
        {
            Console.WriteLine("Exploring our future home!");
        }
    }
}