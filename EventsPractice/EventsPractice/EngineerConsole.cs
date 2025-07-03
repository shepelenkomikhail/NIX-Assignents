namespace EventsPractice;

public class SafeStateChangedEventArgs(bool isOpened, bool isPasswordChanged)
{
    public bool IsOpened { get; set; } = isOpened;
    public bool IsPasswordCorrect { get; set; } = isPasswordChanged;
}

public class EngineerConsole
{
    public void Subscribe(Safe safe)
    {
        safe.StateChanged += OnSafeStateChanged;
    }
    
    private void OnSafeStateChanged(object sender, SafeStateChangedEventArgs e)
    {
        var safe = (Safe)sender;
        string state = e.IsOpened ? "opened" : "closed";
        string passwordState = e.IsPasswordCorrect ? "correct" : "incorrect";
        Console.WriteLine($"Engineer's Console: {safe.Name} An attempt was made to make safe {state}; the password is {passwordState}.");
    }
}