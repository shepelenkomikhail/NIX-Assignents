namespace ConsoleApp1.Entities;

public class CargoShip : Ship
{
    private const int MaxCargoSpeed = 100;
    
    private int _speed;
    public int Speed
    {
        get => _speed;
        set
        {
            if(value < MaxCargoSpeed) _speed = value;
            else throw new ArgumentOutOfRangeException(nameof(Speed));
        }
    } 
    
    public void LoadCargo()
    {
        Console.WriteLine("Loading cargo onto the ship.");
    }
}