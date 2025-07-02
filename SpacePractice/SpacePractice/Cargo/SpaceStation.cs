namespace SpacePractice.Cargo;

public class SpaceStation
{
    public CargoStack<string> TreasureCargo;
    public CargoStack<Food> FoodCargo;

    public SpaceStation(int treasureCargoCapacity, int foodCargoCapacity)
    {
        TreasureCargo = new CargoStack<string>(treasureCargoCapacity);
        FoodCargo = new CargoStack<Food>(foodCargoCapacity);
    }
}