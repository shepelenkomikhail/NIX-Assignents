namespace SpacePractice.Hangar;

public class CargoShip : SpaceShip
{
    public CargoShip(string name) : base(name){}

    public void LoadCargo()
    {
        Console.WriteLine("Loading Cargo.....");
    }
}