namespace BasePatterns.adapter;

public interface IMessageSystem
{
    void SendMessage(string message);
}

public class AlphaSystem : IMessageSystem
{
    public void SendMessage(string message)
    {
        Console.WriteLine("Message sent by Alpha: " + message);
    }
}

public class BetaSystem
{
    public void SendSpecialMessage(string message)
    {
        Console.WriteLine("Special message sent by Beta: " + message);
    }
}

public class BetaToAlphaAdapter: IMessageSystem
{
    BetaSystem _betaSystem = new BetaSystem();

    public BetaToAlphaAdapter(BetaSystem betaSystem)
    {
        _betaSystem = betaSystem;
    }

    public void SendMessage(string message)
    {
        _betaSystem.SendSpecialMessage(message);
    }
    
}