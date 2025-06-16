namespace BasePatterns.singletone;

public class SpaceMission
{
    static void Main(string[] args)
    {
        CommandCenter centralHub = CommandCenter.GetInstance();
        CommandCenter mainCommandCenter = CommandCenter.GetInstance();
        
        centralHub.SendCommand("Command from the central hub");
        
        bool isSameObject = centralHub.Equals(mainCommandCenter);
        
        Console.WriteLine($"Are they the same object? - {isSameObject}");
    }
}