namespace BasePatterns.pattern;

public abstract class SpaceMissionTemplate
{
    public abstract void StartMission();

    protected void CheckSystems()
    {
        Console.WriteLine("Checking systems...");
    }

    public void Refuel()
    {
        Console.WriteLine("Refueling...");
    }

    public void Launch()
    {
        Console.WriteLine("Launching...");
    }

    public void StartEngines()
    {
        Console.WriteLine("Starting engines...");
    }
}

public class MarsMission : SpaceMissionTemplate
{
    public override void StartMission()
    {
        Console.WriteLine("Solar energy usage is okay");
    }
}

public class DeepSpaceMission : SpaceMissionTemplate
{
    public override void StartMission()
    {
        Console.WriteLine("Activation of the fusion engines");
    }
}

public class TouristMission : SpaceMissionTemplate
{
    public override void StartMission()
    {
        Console.WriteLine("Smooth start for passengers");
    }
}


