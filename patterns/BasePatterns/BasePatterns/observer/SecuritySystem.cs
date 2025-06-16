namespace BasePatterns.observer;

public interface IObserver
{
    void Update(string message);
}

public interface IObservable
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify(string message);
}

public class SecuritySystem: IObservable
{
    private List<IObserver> _observers = new();

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(string message)
    {
        foreach (var observer in _observers)
        {
            observer.Update(message);
        }
    }
}

public class ControlCenter : IObserver
{
    public void Update(string message)
    {
        Console.WriteLine($"Notification to the crew: {message}");
    }
}

public class ShieldSystem : IObserver
{
    public void Update(string message)
    {
        Console.WriteLine($"Notification to the shield: {message}");
    }
}

public class EvacuationModule : IObserver
{
    public void Update(string message)
    {
        Console.WriteLine($"Notification to the evacuation module: {message}");
    }
}

