namespace SpacePractice.EarthCommandCenter;

public class EarthCommandCenter
{
    public  string Name { get; }
    private static EarthCommandCenter _instance;

    private EarthCommandCenter(string name)
    {
        Name = name;
    }

    public void SendCommand(string command, SpaceStation commandRecipient)
    {
        Console.WriteLine($"Sending command {command} to recepient {commandRecipient.Name}");
    }

    public static EarthCommandCenter GetInstance(string name)
    {
        return _instance ??= new EarthCommandCenter(name);
    }
}