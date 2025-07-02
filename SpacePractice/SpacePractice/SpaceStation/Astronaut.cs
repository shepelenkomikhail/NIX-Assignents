namespace SpacePractice;

public class Astronaut
{
    public string Name { get; init; }
    public int Id { get; init; }
    
    public Astronaut(string name, int id)
    {
        Name = name;
        Id = id;
    }
}