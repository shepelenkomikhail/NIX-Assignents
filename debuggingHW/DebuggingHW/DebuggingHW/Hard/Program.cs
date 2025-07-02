namespace DebuggingHW;

class Program
{
    static void Main()
    {
        for (int i = 0; i < 5; i++)
        {
            int index = i;
            var ship = new SpaceShip($"Ship_{index}");
            var thread = new Thread(() => ship.Launch());
            thread.Start();
            thread.Join();
        }
    }
}