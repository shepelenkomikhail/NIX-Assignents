namespace BasePatterns.singletone;

public class CommandCenter
{
    private static CommandCenter _instance;

    private CommandCenter() { }

    public static CommandCenter GetInstance()
    {
        if (_instance == null)
        {
            _instance = new CommandCenter();
        }
        return _instance;
    }

    public void SendCommand(string command)
    {
        Console.WriteLine($"Command: {command}");
    }
    
}