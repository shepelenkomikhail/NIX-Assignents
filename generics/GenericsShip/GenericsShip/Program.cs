namespace GenericsShip;

class Program
{
    static void Main(string[] args)
    {
        ArrayResourceList<CrewMember> crews = new ArrayResourceList<CrewMember>();
        ArrayResourceList<Equipment> equipments = new ArrayResourceList<Equipment>();
        
        var georg = new Spacer("Georg", 777, 0.95, 0.65, 0.55);
        var ray = new Colonist("Ray", "CL-89", 0.5, 0.6, 0.9);
        var peter = new Spacer("Peter", 888, 0.95, 0.45, 0.15);
        var gooz = new Spacer("Gooz", 778, 0.93, 0.55, 0.25);
        
        var eq1 = new Equipment("EQ-001", 0.8, 0.6, 0.5);
        var eq2 = new Equipment("EQ-002", 0.5, 0.7, 0.9);
        
        crews.Add(georg);
        crews.Add(ray);
        crews.Add(peter);
        crews.Add(gooz);
        
        equipments.Add(eq1);
        equipments.Add(eq2);
        
        Console.WriteLine("Crew (array):");
        crews.PrintAll();
        Console.WriteLine();

        Console.WriteLine("Equipment:");
        equipments.PrintAll();
        Console.WriteLine();

        Console.WriteLine($"Contains(CrewGeorg) = {crews.Contains(georg)}");
        Console.WriteLine();
        
        crews.RemoveAt(1);
        Console.WriteLine("Crew (array) after removal:");
        crews.PrintAll();
        Console.WriteLine();
        
        crews.Add(gooz);
        crews.Insert(2, peter);

        Console.WriteLine("Crew (array):");
        crews.PrintAll();
        
        Console.WriteLine("---------------");

        var traveller = new TravellerSpacecraft("Traveler");
        var fighter = new FighterSpacecraft("Fighter");
        
        var travellerLauncher = new Launcher<FighterSpacecraft>();
        travellerLauncher.Launch(fighter);
        
        var fighterLauncher = new Launcher<FighterSpacecraft>();
        fighterLauncher.Launch(traveller);
        
        var intLauncher = new Launcher<int>();
        intLauncher.Launch(fighter);
    }
}