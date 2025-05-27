namespace ConsoleApp1.Entities;

public class EngineerCrew : Crew
{
    public void Maintain()
    {
        Console.WriteLine("Engineer is maintaining the ship.");
    }

    public void Repair()
    {
        Console.WriteLine("Engineer is repairing the ship.");
    }
}