namespace ConsoleApp1.Entities;

public abstract class Crew
{
    public string Name {get; set;}
    public string Rank {get; set;}
    public string Status {get; set;}
    
    public static int NumberOfCrew {get; set;}
    
    public Crew()
    {
        NumberOfCrew++;
    }
}