namespace DebuggingExercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!\n\n");

            SpaceShip? ship = new SpaceShip("asdad", new Coordinates(0, 0));

            //TODO: use null-coalescing operator ( ?? )
            Console.WriteLine($"Ship Name: {ship?.name ?? "Ship name is unknown."}");

            //TODO: use null conditional operator
            ship?.Move(5, 10);

            //TODO: use null conditional operator
            Console.WriteLine($"Rover Position: X={ship?.Position.X}, Y={ship?.Position.Y}");
        }
    }
}
