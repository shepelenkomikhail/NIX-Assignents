namespace EventsPractice;

public class Safe
{
    private bool isOpened;
    
    public string Name { get; }
    public string Password { get; private set; }
    public bool IsPasswordCorrect { get; set; }
    
    public event EventHandler<SafeStateChangedEventArgs> StateChanged;
    
    public bool IsOpened
    {
        get => isOpened;
        private set
        {
            if (isOpened != value)
            {
                isOpened = value;
                OnStateChanged(new SafeStateChangedEventArgs(isOpened, IsPasswordCorrect));
            }
        }
    }
    
    public Safe(string name, string password)
    {
        Name = name;
        IsOpened = false;
        Password = password;
        Console.WriteLine($"{Name} - password is set to '{Password}'.");
    }

    public void Open(string enteredPassword)
    {
        if (enteredPassword == Password)
        {
            Console.WriteLine($"{Name} is opened.");
            IsOpened = true;   
        }
        else
        {
            Console.WriteLine($"{Name} – the password is incorrect. Try again.");
        }
    }
    
    public void Close(string enteredPassword)
    {
        if (enteredPassword == Password)
        {
            Console.WriteLine($"{Name} is closed.");
            IsOpened = false; 
        }
        else
        {
            Console.WriteLine($"{Name} – the password is incorrect. Try again.");
        }
    }

    public void OnStateChanged(SafeStateChangedEventArgs e)
    {
        StateChanged?.Invoke(this, e);
    }

    public void SetPassword(string newPassword)
    {
        Password = newPassword;
        Console.WriteLine($"{Name} - password is set to '{Password}'.");
    }
}