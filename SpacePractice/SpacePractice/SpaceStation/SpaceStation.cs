namespace SpacePractice;

public class SpaceStation
{
    private Astronaut[] astronauts =  new Astronaut[16];
    private int astronautCount = 0;
    
    public void AddAstronaut(Astronaut astronaut)
    {
        if (astronautCount >= 16)
        {
            throw new InvalidOperationException("Cannot add more than 16 astronauts.");
        }

        if (astronaut == null)
        {
            throw new ArgumentNullException(nameof(astronaut), "Astronaut cannot be null.");
        }

        for (int i = 0; i < 16; i++)
        {
            if (astronauts[i] == null)
            {
                astronauts[i] = astronaut;
                astronautCount++;
                return;
            }
        }
    }

    public void RemoveAstronaut()
    {
        if (astronautCount > 0)
        {
            astronauts[astronautCount - 1] = null;
            astronautCount--;
        }
    }

    public void RemoveAstronaut(int id)
    {
        if (astronautCount < 1)
        {
            throw new InvalidOperationException("Array is empty. Cannot remove astronaut.");
        }
        
        int astronautIndex = Array.FindIndex(astronauts, a => a != null && a.Id == id);
        
        if (astronautIndex == -1)
        {
            throw new ArgumentException($"No astronaut found with ID {id}.");
        }
        
        astronauts[astronautIndex] = null;
        astronautCount--;
    }
    
    public void RemoveAstronaut(string name)
    {
        if (astronautCount < 1)
        {
            throw new InvalidOperationException("Array is empty. Cannot remove astronaut.");
        }
        
        int astronautIndex = Array.FindIndex(astronauts, a => a != null && a.Name == name);
        
        if (astronautIndex == -1)
        {
            throw new ArgumentException($"No astronaut found with Name {name}.");
        }
        
        astronauts[astronautIndex] = null;
        astronautCount--;
    }
    
    public void ListAstronauts()
    {
        if (astronautCount == 0)
        {
            Console.WriteLine("No astronauts in the space station.");
            return;
        }

        foreach (var astronaut in astronauts)
        {
            if (astronaut != null)
            {
                Console.WriteLine($"Astronaut ID: {astronaut.Id}, Name: {astronaut.Name}");
            }
        }
    }
}