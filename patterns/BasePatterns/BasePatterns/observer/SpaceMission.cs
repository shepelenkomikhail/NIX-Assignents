namespace BasePatterns.observer;

public class SpaceMission
{
    static void Main(string[] args)
    {
        SecuritySystem security = new SecuritySystem();
    
        IObserver[] observers = new IObserver[] { new ControlCenter(), new ShieldSystem(), new EvacuationModule() };
    
        foreach (var observer in observers)
        {
            security.Attach(observer);
        }
        
        security.Notify("ALERT!");
    }
}