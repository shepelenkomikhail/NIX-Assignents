namespace EventsPractice;

class Program
{
    static void Main(string[] args)
    {
        var safe1 = new Safe("Safe 1", "password1");
        var safe2 = new Safe("Safe 2", "password2");
        var safe3 = new Safe("Safe 3", "password3");

        var engineerConsole = new EngineerConsole();

        engineerConsole.Subscribe(safe1);
        engineerConsole.Subscribe(safe2);
        engineerConsole.Subscribe(safe3);

        safe1.Open("password1");
        safe2.Open("passs");
        safe3.Close("password3");

        safe2.Close("password2");
        safe1.Close("password1");
        safe3.Open("password2");
        
        safe3.SetPassword("password2");
        safe3.Close("password2");
    }
}